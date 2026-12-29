// Sinapsis: una fila por grupo (widget, servidor...) y una placa por cada cosa que se vigila.
using System; using System.Collections.Generic; using System.Linq; using System.Windows; using System.Windows.Controls; using System.Windows.Media; using System.Windows.Shapes;

class Enlace { public const int Nada = 0, Bien = 1, Aviso = 2, Caido = 3, SinLuz = 4; public string Corto, Ayuda; public int E; public Geometry Icono;  // Icono: dibujo de 24x24; sin el se escriben las primeras letras
    public static Enlace De(Sitio s) { return new Enlace { Corto = s.X.Grupo != "" ? s.X.Grupo : s.N, Ayuda = (s.X.Grupo != "" ? s.X.Grupo + " · " : "") + s.N + "\n" + s.Txt, E = s.Color == T.Rojo ? Caido : s.Color == T.Ambar ? Aviso : s.Color == T.Verde ? Bien : Nada }; } }
class Tronco { public string N; public List<Enlace> L = new List<Enlace>(); public string Num = "", Luz = "";  // Num: numero que sale junto a la conexion
    public int E { get { var v = L.Where(e => e.E != Enlace.Nada).ToList(); return v.Count == 0 ? Enlace.Nada : v.All(e => e.E == Enlace.Caido) ? Enlace.Caido : v.Any(e => e.E == Enlace.SinLuz) && v.All(e => e.E == Enlace.SinLuz || e.E == Enlace.Caido) ? Enlace.SinLuz : v.Any(e => e.E != Enlace.Bien) ? Enlace.Aviso : Enlace.Bien; } }
    public string Firma { get { return N + "/" + Luz + ":" + string.Join(",", L.Select(e => e.E + e.Corto + e.Ayuda)); } } }

class MapaSinapsis : StackPanel {
    const double Ancho = 286, Alto = 24, Cae = 7, Grueso = 14, Hueco = 7; const int Holgado = 10, MaxFilas = 12;  // con mas de 10 grupos solo se detallan los que tienen algo; los demas salen en placas pequeñas
    readonly List<UIElement> rayos = new List<UIElement>(); readonly List<Tuple<Shape, SolidColorBrush>> late = new List<Tuple<Shape, SolidColorBrush>>(); readonly TextBlock detalle; readonly Canvas c; string firma; bool fase;
    public FrameworkElement Filas0 { get { return c; } }
    public string Motivo; public int Caidos, SinLuz, Datos;
    static readonly Brush Tinta = T.B("#0A0002"); static readonly FontFamily Letra = new FontFamily("Bahnschrift, Segoe UI");
    public MapaSinapsis() { detalle = T.Txt("", 12, T.Suave); Children.Add(detalle); Children.Add(c = new Canvas { Width = Ancho, Margin = new Thickness(0, 7, 0, 0) }); }
    public void Parpadea() { fase = !fase; foreach (var s in late) s.Item1.Fill = fase ? Oscuro(s.Item2) : s.Item2; foreach (var e in rayos) e.Opacity = fase ? 0.35 : 1; }
    static Brush Oscuro(SolidColorBrush b) { var k = b.Color; return T.B(string.Format("#{0:X2}{1:X2}{2:X2}", (int)(k.R * 0.6), (int)(k.G * 0.6), (int)(k.B * 0.6))); }
    static SolidColorBrush Tono(int e) { return (SolidColorBrush)(e == Enlace.Bien ? T.Verde : e == Enlace.Aviso ? T.Mod ? T.Acento : T.B("#FF8A3D") : e == Enlace.Caido ? T.Rojo : e == Enlace.SinLuz ? T.Ambar : T.Carril); }
    void Pon(UIElement e, double x, double y) { Canvas.SetLeft(e, x); Canvas.SetTop(e, y); c.Children.Add(e); }
    void Raya(double x1, double y1, double x2, double y2, Brush b, double g) { c.Children.Add(new Line { X1 = x1, Y1 = y1, X2 = x2, Y2 = y2, Stroke = b, StrokeThickness = g }); }
    static bool Grave(int e) { return e == Enlace.Caido || e == Enlace.SinLuz; }
    public void Pon(List<Tronco> t) {
        string f = string.Join("|", t.Select(q => q.Firma)); if (f == firma) return; firma = f; late.Clear(); rayos.Clear(); c.Children.Clear();
        var l = t.SelectMany(q => q.L).ToList(); int bien = l.Count(e => e.E == Enlace.Bien || e.E == Enlace.Aviso); Caidos = l.Count(e => e.E == Enlace.Caido); SinLuz = l.Count(e => e.E == Enlace.SinLuz); int nada = l.Count(e => e.E == Enlace.Nada); Datos = l.Count - nada;
        detalle.Text = bien + " de " + l.Count + " activos" + (Caidos > 0 ? "  ·  " + Caidos + (Caidos == 1 ? " caído" : " caídos") : "") + (SinLuz > 0 ? "  ·  " + SinLuz + " sin luz" : "") + (nada > 0 && nada < l.Count ? "  ·  " + nada + " sin datos" : "");
        var mal = t.Where(q => Grave(q.E)).OrderBy(q => q.E == Enlace.Caido ? 0 : 1).Select(q => q.N + (q.E == Enlace.Caido ? ": todo caído" : ": sin electricidad")).ToList(); Motivo = mal.Count == 0 ? null : string.Join(" y ", mal.Take(2)) + (mal.Count > 2 ? " y " + (mal.Count - 2) + " más" : "");
        var filas = t; var resto = new List<Tronco>();
        if (t.Count > Holgado) { filas = t.Where(q => q.L.Any(e => e.E > Enlace.Bien)).OrderBy(q => q.E == Enlace.Caido ? 0 : q.E == Enlace.SinLuz ? 1 : 2).Take(MaxFilas).ToList(); resto = t.Except(filas).ToList(); }
        double y = Filas(filas);
        if (resto.Count > 0) {  // los que estan en orden, de tres en tres
            if (filas.Count > 0) { y += 3; var r = T.Txt(T.May(resto.All(q => !Grave(q.E)) ? "En orden" : "Los demás") + "  ·  " + resto.Count, 11, T.Acento, true); Pon(r, 0, y); y += 18; }
            for (int k = 0; k < resto.Count; k++) { var q = resto[k]; double x = k % 3 * 96, yy = y + k / 3 * 19; var p = new Path { Data = T.Mod ? new RectangleGeometry(new Rect(x + 0.5, yy + 0.5, 92, 15), 3, 3) : Dib.Poli(x + 4, yy, x + 94, yy, x + 90, yy + 15, x, yy + 15), Fill = Relleno(q.E), Stroke = T.Mod ? Tono(q.E) : null, ToolTip = q.N + (q.Luz != "" ? "\n" + q.Luz : "") + "\n" + string.Join("\n", q.L.Select(e => e.Ayuda.Replace("\n", " · "))) }; c.Children.Add(p); if (Grave(q.E)) late.Add(Tuple.Create((Shape)p, Tono(q.E)));
                Pon(new TextBlock { Text = (q.Num != "" ? q.Num + "  " : "") + q.N.ToUpperInvariant(), FontFamily = Letra, FontStretch = FontStretches.Condensed, FontSize = 9.5, FontWeight = FontWeights.SemiBold, Foreground = q.E == Enlace.Nada ? T.Suave : T.Mod && !Grave(q.E) ? T.Texto : Tinta, Width = 82, TextAlignment = TextAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, IsHitTestVisible = false }, x + 6, yy + 1.5); }
            y += Math.Ceiling(resto.Count / 3.0) * 19; }
        c.Height = Math.Max(0, y); }
    double Filas(List<Tronco> t) {  // las placas van en columnas: la primera baja, la segunda sube, la tercera baja...
        if (t.Count == 0) return 0; bool num = t.Any(q => q.Num != ""); double x0 = num ? 131 : 112, y = 0; int col = Math.Min(7, Math.Max(5, t.Max(q => q.L.Count))); double paso = (Ancho + Hueco - x0) / col, w = paso - Hueco;
        var tope = new double[col]; var fondo = new double[col]; for (int j = 0; j < col; j++) tope[j] = -1; var bus = new List<UIElement>(); double fin = 0;
        foreach (var q in t) {
            int est = q.E, n = q.L.Count; bool grave = Grave(est); var b = grave ? Tono(est) : T.Acento; double g = grave ? 2 : 1, my = y + 9; fin = my;
            Raya(4, my, 11, my, b, g); Pon(new Rectangle { Width = 5, Height = 5, Fill = b }, 1.5, my - 2.5);
            Pon(new TextBlock { Text = T.May(q.N), FontFamily = T.Eva ? Letra : T.Letra, FontStretch = T.Eva ? FontStretches.Condensed : FontStretches.Normal, FontSize = T.Eva ? 12 : 11, FontWeight = FontWeights.SemiBold, Foreground = grave ? b : T.Texto, Width = est == Enlace.SinLuz ? 78 : 93, TextTrimming = TextTrimming.CharacterEllipsis, ToolTip = q.N + (q.Luz != "" ? "\n" + q.Luz : "") }, 13, y + (T.Eva ? 2 : 1));
            if (est == Enlace.SinLuz) Rayo(91, y);  // rayo tachado: todo el grupo esta sin electricidad
            double yl = y + 14.5; if (num) { Raya(108, yl, x0, yl, b, g); Pon(new TextBlock { Text = q.Num, FontFamily = Letra, FontStretch = FontStretches.Condensed, FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = b, Width = 20, TextAlignment = TextAlignment.Center, IsHitTestVisible = false }, 109, y - 2.5); } else Raya(x0 - 6, yl, x0, yl, b, g);
            for (int j = 0; j < n; j++) {
                int k = j % col; if (j > 0 && k == 0) y += Alto; var e = q.L[j]; bool baja = k % 2 == 0; double x = x0 + k * paso, cae = T.Mod ? 4 : Cae, sube = T.Mod ? 2.5 : 1, a = y + sube + (baja ? 0 : cae), z = y + sube + (baja ? cae : 0);
                if (k > 0) { double u = a + Grueso / 2; Raya(x - Hueco, u, x, u, b, g); var nodo = new Rectangle { Width = 3, Height = 3, Fill = b }; Canvas.SetLeft(nodo, x - Hueco / 2 - 1.5); Canvas.SetTop(nodo, u - 1.5); bus.Add(nodo); if (tope[k] < 0) tope[k] = u; fondo[k] = u; }
                Placa(e, x, w, a, z); }
            y += Alto; }
        for (int k = 1; k < col; k++) if (tope[k] >= 0 && fondo[k] > tope[k]) { double x = x0 + k * paso - Hueco / 2; c.Children.Insert(0, new Line { X1 = x, X2 = x, Y1 = tope[k], Y2 = fondo[k], Stroke = T.Borde, StrokeThickness = 1 }); }  // los palitos que unen las filas
        foreach (var e in bus) c.Children.Add(e); c.Children.Insert(0, new Line { X1 = 4, X2 = 4, Y1 = 0, Y2 = fin, Stroke = T.Acento, StrokeThickness = 2 }); return y + 2; }
    void Placa(Enlace e, double x, double w, double a, double z) {
        if (T.Mod) { Capsula(e, x, w, a, z); return; }
        const double h = Grueso; var g = new Path { Data = Dib.Poli(x, a, x + w, z, x + w, z + h, x, a + h), Fill = Tono(e.E), ToolTip = e.Ayuda }; c.Children.Add(g); if (Grave(e.E)) late.Add(Tuple.Create((Shape)g, Tono(e.E)));
        double u = w * 0.22, v = (z - a) * 0.22; c.Children.Add(new Path { Data = Dib.Poli(x, a - 1.5, x + u, a + v - 1.5, x + u, a + v + 3, x, a + 3), Fill = T.B(T.Eva ? "#FFA033" : "#F8EDE3"), IsHitTestVisible = false }); var tinta = e.E == Enlace.Nada ? T.Tenue : Tinta;
        if (e.Icono != null) { double s = 0.54; Pon(new Path { Data = e.Icono, Stroke = tinta, StrokeThickness = 2.2, StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, IsHitTestVisible = false, RenderTransform = new ScaleTransform(s, s) }, x + w / 2 - 12 * s + 0.5, (a + z) / 2 + h / 2 - 12 * s); }
        else Pon(new TextBlock { Text = (e.Corto.Length > 4 ? e.Corto.Substring(0, 4) : e.Corto).ToUpperInvariant(), FontFamily = Letra, FontStretch = FontStretches.Condensed, FontSize = 9.5, FontWeight = FontWeights.Bold, Foreground = tinta, Width = w, TextAlignment = TextAlignment.Center, IsHitTestVisible = false, RenderTransform = new SkewTransform(0, Math.Atan2(z - a, w) * 180 / Math.PI) }, x + 1, a + 1.5); }
    static Brush Relleno(int e) { return !T.Mod || Grave(e) ? Tono(e) : T.Tinte(Tono(e), e == Enlace.Nada ? 0.45 : 0.28); }
    void Capsula(Enlace e, double x, double w, double a, double z) {  // tema moderno: conector redondeado, solo con contorno si esta bien y encendido si falla
        const double h = Grueso; double r = h / 2, m = Math.Min(r, w / 2 - 0.5); var eje = new LineGeometry(new Point(x + m, a + r), new Point(x + w - m, z + r)); var tono = Tono(e.E); bool grave = Grave(e.E);
        var forma = eje.GetWidenedPathGeometry(new Pen(Brushes.Black, h - 1) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }); forma.FillRule = FillRule.Nonzero; forma = forma.GetOutlinedPathGeometry(); forma.Freeze();
        if (grave) foreach (double k in new[] { 7.0, 4.0 }) c.Children.Add(new Path { Data = forma, Stroke = tono, StrokeThickness = k, Opacity = 0.16, IsHitTestVisible = false });
        var g = new Path { Data = forma, Fill = Relleno(e.E), Stroke = tono, StrokeThickness = 1, ToolTip = e.Ayuda }; c.Children.Add(g); if (grave) late.Add(Tuple.Create((Shape)g, tono)); var tinta = grave ? Tinta : e.E == Enlace.Nada ? T.Suave : T.Texto;
        if (e.Icono != null) { double s = 0.44; Pon(new Path { Data = e.Icono, Stroke = tinta, StrokeThickness = 2.4, StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, IsHitTestVisible = false, RenderTransform = new ScaleTransform(s, s) }, x + w / 2 - 12 * s, (a + z) / 2 + r - 12 * s); }
        else Pon(new TextBlock { Text = (e.Corto.Length > 4 ? e.Corto.Substring(0, 4) : e.Corto).ToUpperInvariant(), FontFamily = Letra, FontStretch = FontStretches.Condensed, FontSize = 8.5, FontWeight = FontWeights.SemiBold, Foreground = tinta, Width = w, TextAlignment = TextAlignment.Center, IsHitTestVisible = false, RenderTransform = new SkewTransform(0, Math.Atan2(z - a, w) * 180 / Math.PI) }, x, a + 1.8); }
    void Rayo(double x, double y) {
        var g = new Canvas { Width = 16, Height = 18, ToolTip = "Sin electricidad", Background = Brushes.Transparent }; g.Children.Add(new Path { Data = Dib.Poli(9.5, 0, 2.5, 10.2, 7, 10.2, 5.2, 18, 13.5, 7, 8.8, 7, 12, 0), Fill = T.Ambar });
        g.Children.Add(new Line { X1 = 1, Y1 = 2.5, X2 = 15, Y2 = 15.5, Stroke = T.Fondo, StrokeThickness = 3.6 }); g.Children.Add(new Line { X1 = 1, Y1 = 2.5, X2 = 15, Y2 = 15.5, Stroke = T.Rojo, StrokeThickness = 2 }); Pon(g, x, y); rayos.Add(g); }
}

class Sinapsis : Modulo {  // junta lo que muestran los demas widgets en sus Enlaces()
    List<Tronco> t = new List<Tronco>(); MapaSinapsis mapa;
    public Sinapsis() { Id = "sinapsis"; Nombre = "Sinapsis"; Kanji = "神経接続"; }
    public override bool Mostrar { get { return t.Count > 0; } }
    protected override UIElement Logo() { return T.Ico(0xE81E, 16, T.Acento); }
    protected override void Construir() { Cuerpo.Children.Add(mapa = new MapaSinapsis()); Vista(); }
    public override void Tic() { Vista(); mapa.Parpadea(); }
    void Vista() {
        t = App.Mods.Where(m => m.Vivo).SelectMany(m => m.Enlaces()).Where(q => q.L.Count > 0).ToList(); mapa.Pon(t);
        Resume(mapa.Caidos > 0 ? mapa.Caidos + (mapa.Caidos == 1 ? " caído" : " caídos") : mapa.Datos == 0 ? "Revisando" : "Todo conectado", mapa.Caidos > 0 ? T.Rojo : mapa.Datos == 0 ? T.Suave : T.Verde); }
}
