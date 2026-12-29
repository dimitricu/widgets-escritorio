// Temas Evangelion (el original y el moderno): digitos de segmentos, ondas de sincronizacion y alarma. Todo se dibuja aqui, sin imagenes.
using System; using System.Collections.Generic; using System.Globalization; using System.Linq; using System.Windows; using System.Windows.Controls; using System.Windows.Media; using System.Windows.Media.Animation;

static class Dib {
    static readonly FontFamily Recta = new FontFamily("Yu Gothic, Yu Gothic UI, MS Gothic"), Mincho = new FontFamily("Yu Mincho, MS Mincho, SimSun, Yu Gothic, MS Gothic"); public static FontFamily Kanji { get { return T.Mod ? Mincho : Recta; } }
    public static void Luz(DrawingContext d, Brush b, Pen fino, Geometry g, double ancho) {  // tema moderno: resplandor hecho con trazos anchos y casi transparentes; mucho mas ligero que un efecto
        for (int i = 3; i > 0; i--) { d.PushOpacity(0.1); d.DrawGeometry(null, new Pen(b, ancho * i) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, g); d.Pop(); } if (fino != null) d.DrawGeometry(null, fino, g); }
    public static Geometry Poli(params double[] p) { var g = new StreamGeometry(); using (var c = g.Open()) { c.BeginFigure(new Point(p[0], p[1]), true, true); for (int i = 2; i < p.Length; i += 2) c.LineTo(new Point(p[i], p[i + 1]), true, false); } g.Freeze(); return g; }
    public static FormattedText Letras(string t, double tam, Brush c, bool kanji = false, bool junta = false) { return new FormattedText(t, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(kanji ? Kanji : T.Mod && !junta ? T.Letra : new FontFamily("Bahnschrift, Segoe UI"), FontStyles.Normal, T.Mod ? FontWeights.SemiBold : FontWeights.Bold, kanji ? FontStretches.Normal : FontStretches.Condensed), Math.Max(1, tam), c, 1.0); }
    public static void Franjas(DrawingContext d, Rect r, Brush a, Brush b, double paso) {  // cinta de peligro
        d.PushClip(new RectangleGeometry(r)); d.DrawRectangle(b, null, r); for (double x = r.Left - r.Height; x < r.Right + paso; x += paso) d.DrawGeometry(a, null, Poli(x, r.Bottom, x + r.Height, r.Top, x + r.Height + paso / 2, r.Top, x + paso / 2, r.Bottom)); d.Pop(); }
}

static class Grano {  // tema moderno: granulado como de pelicula. Es una textura quieta que se dibuja una vez y se repite, asi casi no gasta
    static Brush tela;
    static Brush Tela() {
        if (tela != null) return tela; const int n = 256; var r = new Random(26); var p = new byte[n * n * 4];
        for (int i = 0; i < p.Length; i += 4) { double v = r.NextDouble() + r.NextDouble() - 1; byte a = (byte)(Math.Abs(v) * (v > 0 ? 20 : 40)); p[i] = p[i + 1] = p[i + 2] = v > 0 ? a : (byte)0; p[i + 3] = a; }  // motas claras y oscuras
        var b = System.Windows.Media.Imaging.BitmapSource.Create(n, n, 96, 96, PixelFormats.Pbgra32, null, p, n * 4); b.Freeze(); double lado = n / App.Escala;  // cada mota, un pixel de la pantalla
        var t = new ImageBrush(b) { TileMode = TileMode.Tile, Viewport = new Rect(0, 0, lado, lado), ViewportUnits = BrushMappingMode.Absolute, Stretch = Stretch.Fill }; RenderOptions.SetBitmapScalingMode(t, BitmapScalingMode.NearestNeighbor); t.Freeze(); return tela = t; }
    public static Border Capa(Thickness fuera) { return new Border { Background = Tela(), CornerRadius = T.R(16), Margin = fuera, IsHitTestVisible = false }; }
}

class Digitos : FrameworkElement {  // numeros de siete segmentos; lo que sigue a la barra | sale mas pequeño
    static readonly Geometry[] Seg = { Dib.Poli(0.6, 0, 9.4, 0, 6.9, 2.5, 3.1, 2.5), Dib.Poli(10, 0.6, 10, 8, 8.9, 8.7, 7.5, 7.3, 7.5, 3.1), Dib.Poli(10, 17.4, 10, 10, 8.9, 9.3, 7.5, 10.7, 7.5, 14.9), Dib.Poli(0.6, 18, 9.4, 18, 6.9, 15.5, 3.1, 15.5), Dib.Poli(0, 17.4, 0, 10, 1.1, 9.3, 2.5, 10.7, 2.5, 14.9), Dib.Poli(0, 0.6, 0, 8, 1.1, 8.7, 2.5, 7.3, 2.5, 3.1), Dib.Poli(1.5, 9, 2.8, 7.75, 7.2, 7.75, 8.5, 9, 7.2, 10.25, 2.8, 10.25) };
    static readonly int[] Num = { 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F }; string t = ""; Brush c = Brushes.White;
    public void Pon(string texto, Brush color) { if (t == texto && c == color) return; t = texto; c = color; InvalidateVisual(); }
    static readonly Dictionary<string, ImageSource> halos = new Dictionary<string, ImageSource>();
    ImageSource Halo(int m) {  // el resplandor de cada numero se dibuja una vez y se guarda: el cronometro lo repite muchas veces por segundo
        ImageSource r; string k = m + "/" + c; if (halos.TryGetValue(k, out r)) return r; var v = new DrawingVisual(); using (var d = v.RenderOpen()) { d.PushTransform(new MatrixTransform(3, 0, 0, 3, 12, 12)); for (int i = 0; i < 7; i++) if ((m >> i & 1) != 0) Dib.Luz(d, c, null, Seg[i], 1.5); d.Pop(); }
        var b = new System.Windows.Media.Imaging.RenderTargetBitmap(54, 78, 96, 96, PixelFormats.Pbgra32); b.Render(v); b.Freeze(); return halos[k] = b; }
    static double Ancho(char q) { return q == ':' || q == '.' ? 4 : 11.8; }
    protected override void OnRender(DrawingContext d) {
        double w = 0, k = 1; foreach (char q in t) if (q == '|') k = 0.66; else w += Ancho(q) * k; if (w == 0 || ActualWidth == 0) return;
        double z = Math.Min(ActualHeight / 18, ActualWidth / (w + 2)), x = (ActualWidth - w * z) / 2 + z, y0 = (ActualHeight - 18 * z) / 2; k = 1;
        foreach (char q in t) {
            if (q == '|') { k = 0.66; continue; } double e = z * k; d.PushTransform(new MatrixTransform(e, 0, -0.09 * e, e, x + 0.8 * e, y0 + 18 * z - 18 * e));
            if (q == ':') { d.DrawEllipse(c, null, new Point(1.2, 5.4), 1.25, 1.25); d.DrawEllipse(c, null, new Point(1.2, 12.6), 1.25, 1.25); }
            else if (q == '.') d.DrawEllipse(c, null, new Point(1.2, 16.7), 1.25, 1.25);
            else { int m = q >= '0' && q <= '9' ? Num[q - '0'] : q == '-' ? 0x40 : 0; if (T.Mod && m != 0) d.DrawImage(Halo(m), new Rect(-4, -4, 18, 26)); for (int i = 0; i < 7; i++) { bool si = (m >> i & 1) != 0; if (!si) d.PushOpacity(T.Mod ? 0.05 : 0.09); d.DrawGeometry(c, null, Seg[i]); if (!si) d.Pop(); } }
            d.Pop(); x += Ancho(q) * e; } }
}

class Ondas : FrameworkElement {  // una linea por servicio: juntas si todos responden rapido, separadas si alguno tarda, rota si falla
    static readonly Brush[] Tonos = { T.B("#FF8A1F"), T.B("#4DF0A0"), T.B("#FFC52E"), T.B("#6FB8FF"), T.B("#F4E9DC"), T.B("#C08CFF") }, Modernos = { T.B("#D5B465"), T.B("#8F9BDC"), T.B("#6FCF97"), T.B("#F4F4F5"), T.B("#5A69C4"), T.B("#FF9A5C") };
    // el dibujo se hace una vez, un ciclo mas ancho que el cuadro, y solo se desliza: fluido y casi sin gasto
    double[] nota = new double[0]; bool rehacer = true, anda; double ancho, alto, ciclo; readonly DrawingGroup tira = new DrawingGroup(); readonly TranslateTransform corre = new TranslateTransform();
    public Ondas() { ClipToBounds = true; tira.Transform = corre; }
    public void Pon(double[] n) { if (n.SequenceEqual(nota)) return; nota = n; rehacer = true; InvalidateVisual(); }
    public void Avanza() { if (App.Captura || Mov.SeVe(this)) Anda(); else Quieta(); }
    void Anda() { if (anda || ciclo <= 0) return; anda = true; double x = (corre.X % ciclo + ciclo) % ciclo; corre.BeginAnimation(TranslateTransform.XProperty, Mov.Ritmo(new DoubleAnimation(x, x - ciclo, TimeSpan.FromSeconds(7)) { RepeatBehavior = RepeatBehavior.Forever }, 30)); }
    public void Quieta() { if (!anda) return; anda = false; double x = corre.X; corre.BeginAnimation(TranslateTransform.XProperty, null); corre.X = x % ciclo; }
    protected override void OnRender(DrawingContext d) {
        double w = ActualWidth, h = ActualHeight, m = h / 2; if (w < 10) return;
        if (T.Mod) { var cruz = new Pen(T.Tenue, 1); d.PushOpacity(0.55); for (int i = 1; i < 8; i++) for (int j = 1; j < 4; j += 2) { double x = Math.Round(w * i / 8) + 0.5, y = Math.Round(h * j / 4) + 0.5; d.DrawLine(cruz, new Point(x - 2, y), new Point(x + 2, y)); d.DrawLine(cruz, new Point(x, y - 2), new Point(x, y + 2)); } d.Pop(); }
        else { var raya = new Pen(T.Linea, 1); for (int i = 0; i <= 8; i++) { double x = Math.Round(w * i / 8) + 0.5; d.DrawLine(raya, new Point(x, 0), new Point(x, h)); } d.DrawLine(raya, new Point(0, Math.Round(m) + 0.5), new Point(w, Math.Round(m) + 0.5)); }
        if (rehacer || w != ancho || h != alto) {
            bool iba = anda; Quieta(); rehacer = false; ancho = w; alto = h; double antes = ciclo; ciclo = w / (T.Mod ? 2 : 2.5); if (antes > 0) corre.X *= ciclo / antes; double largo = Math.Ceiling(w + ciclo * 2);
            tira.Children.Clear(); tira.Children.Add(new ImageDrawing(Mov.Copia(largo, h, k => Lineas(k, largo, h, m)), new Rect(-ciclo, 0, largo, h))); if (iba) Anda(); }
        d.DrawDrawing(tira); }
    void Lineas(DrawingContext d, double w, double h, double m) {  // en el moderno cada servicio es un haz: su linea con brillo y sus ecos finos, que la siguen
        for (int i = 0; i < nota.Length; i++) {
            double n = nota[i]; bool roto = n <= 0; if (double.IsNaN(n)) continue; double giro = (100 - n) / 100 * Math.PI * (i % 2 == 0 ? 1 : -1) * (1 + i * 0.15); var b = roto ? T.Rojo : T.Mod ? Modernos[i % Modernos.Length] : Tonos[i % Tonos.Length];
            for (int e = roto || !T.Mod ? 0 : nota.Length <= 3 ? 6 : 2; e >= 0; e--) {
                var g = new StreamGeometry(); double lado = e * 0.13 * (i % 2 == 0 ? 1 : -1);
                using (var c = g.Open()) for (double x = 0; x <= w + 2; x += 2) { double u = x / ciclo * Math.PI * 2 + lado, y = roto ? Math.Sin(u * 4 + i * 2) * Math.Sin(u + i) * m * 0.88 : Math.Sin(u + giro) * m * 0.71; if (x == 0) c.BeginFigure(new Point(x, m - y), false, false); else c.LineTo(new Point(x, m - y), true, true); }  // la rota tambien repite cada ciclo, para que no se note el empalme
                g.Freeze(); if (!T.Mod) { d.PushOpacity(roto ? 1 : 0.85); d.DrawGeometry(null, new Pen(b, roto ? 1.8 : 1.4), g); d.Pop(); } else if (e == 0) Dib.Luz(d, b, new Pen(b, roto ? 1.7 : 1.3), g, 2.4); else { d.PushOpacity(0.5 - e * 0.06); d.DrawGeometry(null, new Pen(b, 0.8), g); d.Pop(); } } } }
}

static class Mov {  // piezas para mover cosas con poco gasto
    public static bool Siempre;  // solo para medir en las pruebas
    public static DoubleAnimation Ritmo(DoubleAnimation a, int cuadros) { Timeline.SetDesiredFrameRate(a, cuadros); return a; }
    public static DoubleAnimation Funde(double a) { return Ritmo(new DoubleAnimation(a, TimeSpan.FromMilliseconds(850)) { EasingFunction = new SineEase { EasingMode = EasingMode.EaseInOut } }, 24); }  // un parpadeo por segundo, sin saltos
    public static System.Windows.Media.Imaging.BitmapSource Copia(double w, double h, Action<DrawingContext> pinta) {  // guarda un dibujo como imagen, a la medida exacta de la pantalla
        double k = App.Escala * (App.Captura ? 2 : 1); var v = new DrawingVisual(); using (var d = v.RenderOpen()) pinta(d); var b = new System.Windows.Media.Imaging.RenderTargetBitmap(Math.Max(1, (int)Math.Round(w * k)), Math.Max(1, (int)Math.Round(h * k)), 96 * k, 96 * k, PixelFormats.Pbgra32); b.Render(v); b.Freeze(); return b; }
    public static bool SeVe(FrameworkElement e) {  // falso si otra ventana lo tapa por completo: entonces no vale la pena moverlo
        if (Siempre) return true; if (!e.IsVisible || e.ActualWidth < 1) return false; var f = System.Windows.PresentationSource.FromVisual(e) as System.Windows.Interop.HwndSource; if (f == null) return false; double w = e.ActualWidth, h = e.ActualHeight;
        foreach (double x in new[] { 0.04, 0.35, 0.65, 0.96 }) foreach (double y in new[] { 0.15, 0.85 }) { var p = e.PointToScreen(new Point(w * x, h * y)); if (W32.WindowFromPoint(new PT { X = (int)p.X, Y = (int)p.Y }) == f.Handle) return true; } return false; }
}

class Sincronia : StackPanel {  // el indice de sincronizacion de un widget; solo existe con el tema Evangelion
    readonly TextBlock n, k; readonly Ondas o; readonly Border marco; double alto;
    public bool Plegada { get { return marco.Visibility != Visibility.Visible; } set { if (value != Plegada) marco.Visibility = value ? Visibility.Collapsed : Visibility.Visible; } }
    public double Alto { get { if (!Plegada && marco.ActualHeight > 0) alto = marco.ActualHeight + marco.Margin.Top; return alto; } }
    public Sincronia(string ayuda = "Qué tan rápido responden tus servicios.") {
        var d = new DockPanel(); n = T.Al(T.Txt("--.- %", 25, T.Verde, true), Dock.Right); n.VerticalAlignment = VerticalAlignment.Center; d.Children.Add(n);
        var l = new StackPanel { VerticalAlignment = VerticalAlignment.Center }; l.Children.Add(T.Txt("ÍNDICE DE SINCRONIZACIÓN", T.Mod ? 11 : 12, T.Mod ? T.Suave : T.Acento, true)); k = T.Txt("同調率", 11, T.Suave, true); k.FontFamily = new FontFamily((T.Mod ? "Segoe UI" : "Bahnschrift") + ", Yu Gothic, MS Gothic"); if (T.Mod) { k.FontWeight = FontWeights.Normal; k.Foreground = T.Tenue; } l.Children.Add(k); d.Children.Add(l); Children.Add(d);
        Children.Add(marco = new Border { BorderBrush = T.Borde, BorderThickness = new Thickness(1), Background = T.Oscuro, Margin = new Thickness(0, 4, 0, 0), Child = o = new Ondas { Height = T.Mod ? 44 : 50 } }); Margin = new Thickness(0, 0, 0, 9);
        ToolTip = ayuda + "\nContestar en menos de 0,3 s vale 100 y a partir de 2 s vale 60.\nUna falla vale 0."; }
    static double Nota(Sitio s) { return s.Color == T.Rojo ? 0 : s.Ok == null || s.Color == T.Suave ? double.NaN : s.Fallos > 0 ? 50 : Vale(s.Ms); }
    public static double Vale(double ms) { return 100 - 40 * Math.Max(0, Math.Min(1, (ms - 300) / 1700)); }
    public void Pon(IEnumerable<Sitio> l) {
        var s = l.ToList(); var v = s.Select(Nota).ToArray(); var u = v.Where(x => !double.IsNaN(x)).ToArray(); var ms = s.Where(x => x.Ok == true && x.Fallos == 0).Select(x => (double)x.Ms).ToArray(); Pon(v, u.Length == 0 ? double.NaN : u.Average(), u.Any(x => x <= 0), ms.Length == 0 ? double.NaN : ms.Average()); }
    public void Pon(double[] ondas, double p, bool falla, double ms) {
        o.Pon(ondas); k.Text = "同調率" + (double.IsNaN(ms) ? "" : "  ·  responde en " + Math.Round(ms) + " ms"); if (double.IsNaN(p)) { n.Text = "--.- %"; n.Foreground = T.Suave; return; }
         n.Text = p.ToString("0.0", CultureInfo.InvariantCulture) + " %"; n.Foreground = falla ? T.Rojo : p < 80 ? T.Ambar : T.Verde; }
    public void Avanza() { o.Avanza(); }
    public void Quieta() { o.Quieta(); }
}

class Alarma : FrameworkElement {  // hexagonos de emergencia con el motivo en el centro; se acomoda al alto que le den
    string motivo = "", nombre = ""; bool fase; static readonly Brush Negro = T.B("#0A0002"), Rojo = T.B("#FF2A1C"), Medio = T.B("#B3140C"), Bajo = T.B("#4A0906");
    readonly DrawingGroup otra = new DrawingGroup { Opacity = 0 }; ImageSource una; double ancho, alto; bool rehacer;  // dos dibujos guardados; el segundo aparece y desaparece encima del primero
    public void Pon(string t, string n) { if (motivo == t && nombre == n) return; motivo = t; nombre = n; rehacer = true; InvalidateVisual(); }
    public void Parpadea() { fase = !fase; if (App.Captura || Mov.SeVe(this)) otra.BeginAnimation(DrawingGroup.OpacityProperty, Mov.Funde(fase ? 1 : 0)); }
    protected override void OnRender(DrawingContext d) {
        double w = ActualWidth, h = ActualHeight, z = w / 286; if (w < 10 || h < 20 * z) return;  // aun sin medir
        if (rehacer || una == null || w != ancho || h != alto) { rehacer = false; ancho = w; alto = h; una = Mov.Copia(w, h, k => Dibuja(k, w, h, z, false)); otra.Children.Clear(); otra.Children.Add(new ImageDrawing(Mov.Copia(w, h, k => Dibuja(k, w, h, z, true)), new Rect(0, 0, w, h))); }
        d.DrawImage(una, new Rect(0, 0, w, h)); d.DrawDrawing(otra); }
    void Dibuja(DrawingContext d, double w, double h, double z, bool fase) {
        d.PushClip(new RectangleGeometry(new Rect(0, 0, w, h))); d.DrawRectangle(Negro, null, new Rect(0, 0, w, h));
        if (T.Mod) { Moderna(d, w, h, z, fase); d.Pop(); return; }
        double r = 25 * z, a = r * 0.866; var hex = Dib.Poli(r, 0, r / 2, a, -r / 2, a, -r, 0, -r / 2, -a, r / 2, -a); var sube = Dib.Poli(-5 * z, -7 * z, 5 * z, -7 * z, 0, -15 * z); var baja = Dib.Poli(-5 * z, 7 * z, 5 * z, 7 * z, 0, 15 * z); var borde = new Pen(Negro, 1.6 * z); var t = Dib.Letras("EMERGENCIA", 7.6 * z, Negro);
        for (int c = 0; c * r * 1.5 < w + r; c++) for (int f = 0; f * a * 2 < h + 2 * a; f++) {
            int q = (c * 7 + f * 5) % 6; var b = q == 0 ? Bajo : (q % 2 == 0) == fase ? Rojo : Medio; d.PushTransform(new TranslateTransform(c * r * 1.5, f * a * 2 + (c % 2 == 0 ? 0 : a))); d.DrawGeometry(b, borde, hex); if (q != 0) { d.DrawGeometry(Negro, null, sube); d.DrawGeometry(Negro, null, baja); d.DrawText(t, new Point(-t.Width / 2, -t.Height / 2)); } d.Pop(); }
        double u = h / z, cinta = Math.Min(8, u * 0.085) * z; Dib.Franjas(d, new Rect(0, 0, w, cinta), Rojo, Negro, 14 * z); Dib.Franjas(d, new Rect(0, h - cinta, w, cinta), Rojo, Negro, 14 * z);
        bool alto = u >= 48; double cabe = w - 34 * z; var k = Dib.Letras("非常事態", (alto ? 15 : 13) * z, Rojo, true); var n = Dib.Letras(nombre.ToUpperInvariant(), 12 * z, Rojo); if (!alto) cabe -= k.Width + 8 * z;
        double tam = 13.5; var m = Dib.Letras(motivo, tam * z, Brushes.White); while (m.Width > cabe && tam > 9.5) m = Dib.Letras(motivo, (tam -= 0.5) * z, Brushes.White); if (m.Width > cabe) { m.MaxTextWidth = cabe; m.MaxLineCount = 1; m.Trimming = TextTrimming.CharacterEllipsis; }
        double arriba = k.Width + 8 * z + n.Width, an = (alto ? Math.Max(arriba, m.Width) : k.Width + 8 * z + m.Width) + 20 * z, al = alto ? Math.Min(h - 2 * cinta - 2 * z, k.Height + m.Height + 5 * z) : h - 2 * cinta - 4 * z, x = (w - an) / 2, y = (h - al) / 2;
        d.DrawRectangle(Negro, new Pen(Rojo, 1.4 * z), new Rect(x, y, an, al));
        if (alto) { double yk = h / 2 - (k.Height + m.Height) / 2; d.DrawText(k, new Point((w - arriba) / 2, yk)); d.DrawText(n, new Point((w - arriba) / 2 + k.Width + 8 * z, yk + (k.Height - n.Height) / 2)); d.DrawText(m, new Point((w - m.Width) / 2, yk + k.Height)); }
        else { d.DrawText(k, new Point(x + 10 * z, (h - k.Height) / 2)); d.DrawText(m, new Point(x + 18 * z + k.Width, (h - m.Height) / 2)); }
        d.Pop(); }
    void Moderna(DrawingContext d, double w, double h, double z, bool fase) {  // paneles de cristal rojo con el contorno encendido
        var fondo = T.B("#120807"); d.DrawRectangle(fondo, null, new Rect(0, 0, w, h)); double r = 27 * z, a = r * 0.866, k0 = 0.95; var hex = Dib.Poli(r * k0, 0, r / 2 * k0, a * k0, -r / 2 * k0, a * k0, -r * k0, 0, -r / 2 * k0, -a * k0, r / 2 * k0, -a * k0);
        var sube = Dib.Poli(-5 * z, -8 * z, 5 * z, -8 * z, 0, -16 * z); var baja = Dib.Poli(-5 * z, 8 * z, 5 * z, 8 * z, 0, 16 * z); var linea = new Pen(T.Rojo, 0.9 * z); var t = Dib.Letras("EMERGENCIA", 7 * z, T.Rojo); var tl = Dib.Letras("EMERGENCIA", 7 * z, Brushes.White); var vidrio = T.B("#3A1711"); var vivo = T.B("#8F2413");
        for (int c = 0; c * r * 1.5 < w + r; c++) for (int f = 0; f * a * 2 < h + 2 * a; f++) {
            int q = (c * 7 + f * 5) % 6; bool luz = q % 3 == (fase ? 0 : 1); d.PushTransform(new TranslateTransform(c * r * 1.5, f * a * 2 + (c % 2 == 0 ? 0 : a)));
            d.DrawGeometry(luz ? vivo : vidrio, null, hex); if (luz) Dib.Luz(d, T.Rojo, linea, hex, 2 * z); else { d.PushOpacity(0.6); d.DrawGeometry(null, linea, hex); d.Pop(); }
            d.DrawGeometry(luz ? T.Rojo : null, linea, sube); d.DrawGeometry(luz ? T.Rojo : null, linea, baja); var x = luz ? tl : t; d.DrawText(x, new Point(-x.Width / 2, -x.Height / 2)); d.Pop(); }
        double u = h / z; bool alto = u >= 48; double cabe = w - 40 * z; var k = Dib.Letras("非常事態", (alto ? 16 : 13) * z, T.Rojo, true); var n = Dib.Letras(nombre.ToUpperInvariant(), 10.5 * z, T.Acento); if (!alto) cabe -= k.Width + 8 * z;
        double tam = 13; var m = Dib.Letras(motivo, tam * z, Brushes.White); while (m.Width > cabe && tam > 9.5) m = Dib.Letras(motivo, (tam -= 0.5) * z, Brushes.White); if (m.Width > cabe) { m.MaxTextWidth = cabe; m.MaxLineCount = 1; m.Trimming = TextTrimming.CharacterEllipsis; }
        double arriba = k.Width + 9 * z + n.Width, an = (alto ? Math.Max(arriba, m.Width) : k.Width + 8 * z + m.Width) + 26 * z, al = alto ? Math.Min(h - 8 * z, k.Height + m.Height + 12 * z) : h - 8 * z, px = (w - an) / 2, py = (h - al) / 2; var caja = new RectangleGeometry(new Rect(px, py, an, al), 3 * z, 3 * z);
        d.DrawGeometry(T.B("#141416"), null, caja); Dib.Luz(d, T.Rojo, new Pen(T.Rojo, 1.2 * z), caja, 2.4 * z);
        if (alto) { double yk = h / 2 - (k.Height + m.Height) / 2; d.DrawText(k, new Point((w - arriba) / 2, yk)); d.DrawText(n, new Point((w - arriba) / 2 + k.Width + 9 * z, yk + (k.Height - n.Height) / 2)); d.DrawText(m, new Point((w - m.Width) / 2, yk + k.Height)); }
        else { d.DrawText(k, new Point(px + 13 * z, (h - k.Height) / 2)); d.DrawText(m, new Point(px + 21 * z + k.Width, (h - m.Height) / 2)); } }
}
