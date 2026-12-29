// Tema Evangelion: digitos de segmentos, ondas de sincronizacion y alarma. Todo se dibuja aqui, sin imagenes.
using System; using System.Collections.Generic; using System.Globalization; using System.Linq; using System.Windows; using System.Windows.Controls; using System.Windows.Media;

static class Dib {
    public static readonly FontFamily Kanji = new FontFamily("Yu Gothic, Yu Gothic UI, MS Gothic");
    public static Geometry Poli(params double[] p) { var g = new StreamGeometry(); using (var c = g.Open()) { c.BeginFigure(new Point(p[0], p[1]), true, true); for (int i = 2; i < p.Length; i += 2) c.LineTo(new Point(p[i], p[i + 1]), true, false); } g.Freeze(); return g; }
    public static FormattedText Letras(string t, double tam, Brush c, bool kanji = false) { return new FormattedText(t, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(kanji ? Kanji : new FontFamily("Bahnschrift, Segoe UI"), FontStyles.Normal, FontWeights.Bold, kanji ? FontStretches.Normal : FontStretches.Condensed), Math.Max(1, tam), c, 1.0); }
    public static void Franjas(DrawingContext d, Rect r, Brush a, Brush b, double paso) {  // cinta de peligro
        d.PushClip(new RectangleGeometry(r)); d.DrawRectangle(b, null, r); for (double x = r.Left - r.Height; x < r.Right + paso; x += paso) d.DrawGeometry(a, null, Poli(x, r.Bottom, x + r.Height, r.Top, x + r.Height + paso / 2, r.Top, x + paso / 2, r.Bottom)); d.Pop(); }
}

class Digitos : FrameworkElement {  // numeros de siete segmentos; lo que sigue a la barra | sale mas pequeño
    static readonly Geometry[] Seg = { Dib.Poli(0.6, 0, 9.4, 0, 6.9, 2.5, 3.1, 2.5), Dib.Poli(10, 0.6, 10, 8, 8.9, 8.7, 7.5, 7.3, 7.5, 3.1), Dib.Poli(10, 17.4, 10, 10, 8.9, 9.3, 7.5, 10.7, 7.5, 14.9), Dib.Poli(0.6, 18, 9.4, 18, 6.9, 15.5, 3.1, 15.5), Dib.Poli(0, 17.4, 0, 10, 1.1, 9.3, 2.5, 10.7, 2.5, 14.9), Dib.Poli(0, 0.6, 0, 8, 1.1, 8.7, 2.5, 7.3, 2.5, 3.1), Dib.Poli(1.5, 9, 2.8, 7.75, 7.2, 7.75, 8.5, 9, 7.2, 10.25, 2.8, 10.25) };
    static readonly int[] Num = { 0x3F, 0x06, 0x5B, 0x4F, 0x66, 0x6D, 0x7D, 0x07, 0x7F, 0x6F }; string t = ""; Brush c = Brushes.White;
    public void Pon(string texto, Brush color) { if (t == texto && c == color) return; t = texto; c = color; InvalidateVisual(); }
    static double Ancho(char q) { return q == ':' || q == '.' ? 4 : 11.8; }
    protected override void OnRender(DrawingContext d) {
        double w = 0, k = 1; foreach (char q in t) if (q == '|') k = 0.66; else w += Ancho(q) * k; if (w == 0 || ActualWidth == 0) return;
        double z = Math.Min(ActualHeight / 18, ActualWidth / (w + 2)), x = (ActualWidth - w * z) / 2 + z, y0 = (ActualHeight - 18 * z) / 2; k = 1;
        foreach (char q in t) {
            if (q == '|') { k = 0.66; continue; } double e = z * k; d.PushTransform(new MatrixTransform(e, 0, -0.09 * e, e, x + 0.8 * e, y0 + 18 * z - 18 * e));
            if (q == ':') { d.DrawEllipse(c, null, new Point(1.2, 5.4), 1.25, 1.25); d.DrawEllipse(c, null, new Point(1.2, 12.6), 1.25, 1.25); }
            else if (q == '.') d.DrawEllipse(c, null, new Point(1.2, 16.7), 1.25, 1.25);
            else { int m = q >= '0' && q <= '9' ? Num[q - '0'] : q == '-' ? 0x40 : 0; for (int i = 0; i < 7; i++) { bool si = (m >> i & 1) != 0; if (!si) d.PushOpacity(0.09); d.DrawGeometry(c, null, Seg[i]); if (!si) d.Pop(); } }
            d.Pop(); x += Ancho(q) * e; } }
}

class Ondas : FrameworkElement {  // una linea por servicio: juntas si todos responden rapido, separadas si alguno tarda, rota si falla
    static readonly Brush[] Tonos = { T.B("#FF8A1F"), T.B("#4DF0A0"), T.B("#FFC52E"), T.B("#6FB8FF"), T.B("#F4E9DC"), T.B("#C08CFF") }; double[] nota = new double[0]; double fase;
    public void Pon(double[] n) { nota = n; InvalidateVisual(); }
    public void Avanza() { fase += 0.7; InvalidateVisual(); }
    protected override void OnRender(DrawingContext d) {
        double w = ActualWidth, h = ActualHeight, m = h / 2; if (w < 10) return; d.PushClip(new RectangleGeometry(new Rect(0, 0, w, h)));
        var raya = new Pen(T.Linea, 1); for (int i = 0; i <= 8; i++) { double x = Math.Round(w * i / 8) + 0.5; d.DrawLine(raya, new Point(x, 0), new Point(x, h)); } d.DrawLine(raya, new Point(0, Math.Round(m) + 0.5), new Point(w, Math.Round(m) + 0.5));
        for (int i = 0; i < nota.Length; i++) {
            double n = nota[i]; bool roto = n <= 0; if (double.IsNaN(n)) continue; double giro = (100 - n) / 100 * Math.PI * (i % 2 == 0 ? 1 : -1) * (1 + i * 0.15); var g = new StreamGeometry();
            using (var c = g.Open()) for (double x = 0; x <= w + 3; x += 3) {
                double u = x / w * Math.PI * 5, y = roto ? Math.Sin(u * 3.7 + i * 2 + fase * 2) * Math.Sin(u * 1.3 + i) * m * 0.92 : Math.Sin(u + fase + giro) * m * 0.7; if (x == 0) c.BeginFigure(new Point(x, m - y), false, false); else c.LineTo(new Point(x, m - y), true, true); }
            g.Freeze(); var p = new Pen(roto ? T.Rojo : Tonos[i % Tonos.Length], roto ? 1.8 : 1.4); d.PushOpacity(roto ? 1 : 0.85); d.DrawGeometry(null, p, g); d.Pop(); }
        d.Pop(); }
}

class Sincronia : StackPanel {  // el indice de sincronizacion de un widget; solo existe con el tema Evangelion
    readonly TextBlock n, k; readonly Ondas o; readonly Border marco; double alto;
    public bool Plegada { get { return marco.Visibility != Visibility.Visible; } set { if (value != Plegada) marco.Visibility = value ? Visibility.Collapsed : Visibility.Visible; } }
    public double Alto { get { if (!Plegada && marco.ActualHeight > 0) alto = marco.ActualHeight + marco.Margin.Top; return alto; } }
    public Sincronia(string ayuda = "Qué tan rápido responden tus servicios.") {
        var d = new DockPanel(); n = T.Al(T.Txt("--.- %", 25, T.Verde, true), Dock.Right); n.VerticalAlignment = VerticalAlignment.Center; d.Children.Add(n);
        var l = new StackPanel { VerticalAlignment = VerticalAlignment.Center }; l.Children.Add(T.Txt("ÍNDICE DE SINCRONIZACIÓN", 12, T.Acento, true)); k = T.Txt("同調率", 11, T.Suave, true); k.FontFamily = new FontFamily("Bahnschrift, Yu Gothic, MS Gothic"); l.Children.Add(k); d.Children.Add(l); Children.Add(d);
        Children.Add(marco = new Border { BorderBrush = T.Borde, BorderThickness = new Thickness(1), Background = T.Oscuro, Margin = new Thickness(0, 4, 0, 0), Child = o = new Ondas { Height = 50 } }); Margin = new Thickness(0, 0, 0, 9);
        ToolTip = ayuda + "\nContestar en menos de 0,3 s vale 100 y a partir de 2 s vale 60.\nUna falla vale 0."; }
    static double Nota(Sitio s) { return s.Color == T.Rojo ? 0 : s.Ok == null || s.Color == T.Suave ? double.NaN : s.Fallos > 0 ? 50 : Vale(s.Ms); }
    public static double Vale(double ms) { return 100 - 40 * Math.Max(0, Math.Min(1, (ms - 300) / 1700)); }
    public void Pon(IEnumerable<Sitio> l) {
        var s = l.ToList(); var v = s.Select(Nota).ToArray(); var u = v.Where(x => !double.IsNaN(x)).ToArray(); var ms = s.Where(x => x.Ok == true && x.Fallos == 0).Select(x => (double)x.Ms).ToArray(); Pon(v, u.Length == 0 ? double.NaN : u.Average(), u.Any(x => x <= 0), ms.Length == 0 ? double.NaN : ms.Average()); }
    public void Pon(double[] ondas, double p, bool falla, double ms) {
        o.Pon(ondas); k.Text = "同調率" + (double.IsNaN(ms) ? "" : "  ·  responde en " + Math.Round(ms) + " ms"); if (double.IsNaN(p)) { n.Text = "--.- %"; n.Foreground = T.Suave; return; }
         n.Text = p.ToString("0.0", CultureInfo.InvariantCulture) + " %"; n.Foreground = falla ? T.Rojo : p < 80 ? T.Ambar : T.Verde; }
    public void Avanza() { o.Avanza(); }
}

class Alarma : FrameworkElement {  // hexagonos de emergencia con el motivo en el centro; se acomoda al alto que le den
    string motivo = "", nombre = ""; bool fase; static readonly Brush Negro = T.B("#0A0002"), Rojo = T.B("#FF2A1C"), Medio = T.B("#B3140C"), Bajo = T.B("#4A0906");
    public void Pon(string t, string n) { if (motivo == t && nombre == n) return; motivo = t; nombre = n; InvalidateVisual(); }
    public void Parpadea() { fase = !fase; InvalidateVisual(); }
    protected override void OnRender(DrawingContext d) {
        double w = ActualWidth, h = ActualHeight, z = w / 286; if (w < 10 || h < 20 * z) return;  // aun sin medir
        d.PushClip(new RectangleGeometry(new Rect(0, 0, w, h))); d.DrawRectangle(Negro, null, new Rect(0, 0, w, h));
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
}
