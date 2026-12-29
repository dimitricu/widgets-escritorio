// Piezas comunes: colores, textos, JSON, ajustes y llamadas a Windows.
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.Runtime.InteropServices; using System.Text;
using System.Windows; using System.Windows.Controls; using System.Windows.Input; using System.Windows.Media; using System.Windows.Media.Imaging;

static class T {  // tema: un solo sitio para cambiar los colores
    static readonly Dictionary<string, SolidColorBrush> cache = new Dictionary<string, SolidColorBrush>();
    public static SolidColorBrush B(string h) {
        SolidColorBrush b; if (cache.TryGetValue(h, out b)) return b;
        b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(h)); b.Freeze(); return cache[h] = b; }
    public const string Cobre = "#553A29", Durazno = "#F0B27A";
    // Para ofrecer otro color en el panel: una linea aqui
    public static readonly string[][] Fondos = { new[] { "Cobre", Cobre }, new[] { "Grafito", "#36393F" }, new[] { "Negro", "#1D1E21" }, new[] { "Azul", "#1F3B54" }, new[] { "Verde", "#29443A" }, new[] { "Ciruela", "#46324F" }, new[] { "Vino", "#552A33" } },
        Acentos = { new[] { "Durazno", Durazno }, new[] { "Amarillo", "#F2D06B" }, new[] { "Verde", "#93D69A" }, new[] { "Celeste", "#84C0F2" }, new[] { "Lila", "#BBA6F5" }, new[] { "Rosa", "#F39DBB" }, new[] { "Blanco", "#ECECEC" } };
    public static Image Imagen(string f, double alto) {
        try { var b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.DecodePixelHeight = (int)alto * 2; b.UriSource = new Uri(f); b.EndInit(); b.Freeze(); var i = new Image { Source = b, Height = alto, VerticalAlignment = VerticalAlignment.Center }; RenderOptions.SetBitmapScalingMode(i, BitmapScalingMode.HighQuality); return i; } catch (Exception) { return null; } }
    public static Brush Verde, Ambar, Rojo;  // estados
    public static bool Eva, Mod;  // Eva: los dos temas Evangelion, con sus letras, esquinas y dibujos propios. Mod: ademas es el moderno, carbon y dorado con brillo
    public static CornerRadius R(double r) { return new CornerRadius(Mod ? Math.Min(r, 3) : Eva ? 0 : r); }
    public static string May(string t) { return Eva ? t.ToUpper(CultureInfo.InvariantCulture) : t; }
    public static Brush Fondo, Borde, Linea, Oscuro, Carril, Boton, BotonSobre, Texto, Suave, Tenue, Acento, Apagado, Cabeza, Trazo = Brushes.White;
    static T() { Usa(Cobre, Durazno); }
    static Brush Mezcla(string h, byte con, double k) { var c = B(h).Color; Func<byte, int> m = v => (int)Math.Round(v + (con - v) * k); return B(string.Format("#{0:X2}{1:X2}{2:X2}", m(c.R), m(c.G), m(c.B))); }
    public static void Usa(string f, string a, int tema = 0) {
        bool eva = Eva = tema > 0; Mod = tema == 2; Verde = B(eva ? "#4DF0A0" : "#8CC66D"); Ambar = B(eva ? "#FFC52E" : "#F2D06B"); Rojo = B(eva ? "#FF3B2C" : "#FFA28C"); Trazo = eva ? B("#FF8A1F") : Brushes.White; Letra = eva ? LetraEva : LetraNormal; Estira = eva ? FontStretches.SemiCondensed : FontStretches.Normal;
        if (!eva) { Clasico(f, a); Cabeza = Texto; return; }
        if (Mod) {
            Verde = B("#6FCF97"); Ambar = B("#FFB02E"); Rojo = B("#FF4A2E"); Trazo = B("#F4F4F5"); Letra = LetraMod; Estira = FontStretches.Normal; Fondo = B("#18181B"); Borde = B("#3A3A40"); Linea = B("#2A2A2E"); Oscuro = B("#212125"); Carril = B("#34343A");
            Boton = B("#2B2B30"); BotonSobre = B("#3D3D44"); Texto = Cabeza = B("#FAFAFA"); Suave = B("#A9A9B3"); Tenue = B("#7C7C86"); Acento = B("#D5B465"); Apagado = B("#45454D"); return; }
        Fondo = B("#0B0607"); Borde = B("#8A4B12"); Linea = B("#2C160C"); Oscuro = B("#160A07"); Carril = B("#33190D"); Boton = B("#2E1609"); BotonSobre = B("#54290E"); Texto = B("#F6ECE0"); Suave = B("#D9A77C"); Tenue = B("#8C6B50"); Acento = Cabeza = B("#FF8A1F"); Apagado = B("#4A2F1E"); }
    public static SolidColorBrush Tinte(Brush b, double k) { var c = ((SolidColorBrush)b).Color; var f = ((SolidColorBrush)Fondo).Color; Func<byte, byte, int> m = (x, y) => (int)Math.Round(y + (x - y) * k); return B(string.Format("#{0:X2}{1:X2}{2:X2}", m(c.R, f.R), m(c.G, f.G), m(c.B, f.B))); }  // el color apagado sobre el fondo
    static void Clasico(string f, string a) {  // del color de fondo salen los demas tonos; el cobre usa los suyos, elegidos a mano
        bool c = f == Cobre; Fondo = B(f); Acento = B(a); Borde = c ? B("#705542") : Mezcla(f, 255, 0.15); Linea = c ? B("#62473A") : Mezcla(f, 255, 0.07); Oscuro = c ? B("#36251A") : Mezcla(f, 0, 0.37); Carril = c ? B("#725643") : Mezcla(f, 255, 0.17);
        Boton = c ? B("#6B503D") : Mezcla(f, 255, 0.12); BotonSobre = c ? B("#7E624E") : Mezcla(f, 255, 0.21); Texto = c ? B("#F8EDE3") : Mezcla(f, 255, 0.93); Suave = c ? B("#DCC3AC") : Mezcla(f, 255, 0.7); Tenue = c ? B("#A68B76") : Mezcla(f, 255, 0.45); Apagado = c ? B("#836753") : Mezcla(f, 255, 0.24); }
    public static FontFamily Letra; public static FontStretch Estira; static readonly FontFamily LetraNormal = new FontFamily("Segoe UI"), LetraEva = new FontFamily("Bahnschrift, Segoe UI"), LetraMod = new FontFamily("Segoe UI Variable Text, Segoe UI"); public static readonly FontFamily Iconos = new FontFamily("Segoe MDL2 Assets");
    public static TextBlock Txt(string t, double tam, Brush c, bool semi = false) {
        var b = new TextBlock { Text = t, FontSize = tam, Foreground = c, TextTrimming = TextTrimming.CharacterEllipsis }; if (semi) b.FontWeight = FontWeights.SemiBold; return b; }
    public static TextBlock Ico(int codigo, double tam, Brush c) { return new TextBlock { Text = ((char)codigo).ToString(), FontFamily = Iconos, FontSize = tam, Foreground = c, VerticalAlignment = VerticalAlignment.Center }; }
    public static T1 Al<T1>(T1 e, Dock d) where T1 : UIElement { DockPanel.SetDock(e, d); return e; }
    public static void Clic(FrameworkElement e, Action a) { e.Cursor = Cursors.Hand; e.MouseLeftButtonDown += (s, x) => { x.Handled = true; App.Seguro("clic", a); }; }
    public static Border Boton_(string t, Action a) {
        var b = new Border { Background = Boton, CornerRadius = T.R(8), Padding = new Thickness(10, 7, 10, 8), Child = new TextBlock { Text = t, FontSize = 13, Foreground = Texto, HorizontalAlignment = HorizontalAlignment.Center } };
        b.MouseEnter += (s, e) => b.Background = BotonSobre; b.MouseLeave += (s, e) => b.Background = Boton; Clic(b, a); return b; }
    public static string Tiempo(double s) {
        if (s < 60) return "menos de 1 min"; if (s < 3600) return Math.Floor(s / 60) + " min";
        if (s < 86400) return Math.Floor(s / 3600) + " h " + Math.Floor(s % 3600 / 60) + " min"; return Math.Floor(s / 86400) + " d " + Math.Floor(s % 86400 / 3600) + " h"; }
}

static class Tamano {  // agranda cada pieza a pixeles enteros; estirar la ventana completa dejaba las letras borrosas
    static readonly System.Runtime.CompilerServices.ConditionalWeakTable<object, object> hechos = new System.Runtime.CompilerServices.ConditionalWeakTable<object, object>();
    static readonly DependencyProperty[] Medidas = { FrameworkElement.WidthProperty, FrameworkElement.HeightProperty, FrameworkElement.MinWidthProperty, FrameworkElement.MaxHeightProperty, TextBlock.FontSizeProperty },
        Bordes = { FrameworkElement.MarginProperty, Border.PaddingProperty, TextBlock.PaddingProperty };
    static double E(double v) { return double.IsNaN(v) || double.IsInfinity(v) || v == 0 ? v : Math.Max(1, Math.Round(Math.Abs(v) * App.Zoom)) * Math.Sign(v); }
    static bool Nuevo(object o) { object x; if (hechos.TryGetValue(o, out x)) return false; hechos.Add(o, null); return true; }
    static void Mide(DependencyObject o) {
        foreach (var p in Medidas) { var v = o.ReadLocalValue(p); if (v is double && !(o is ScrollViewer && p == FrameworkElement.MaxHeightProperty)) o.SetValue(p, E((double)v)); }
        foreach (var p in Bordes) { var v = o.ReadLocalValue(p); if (v is Thickness) { var t = (Thickness)v; o.SetValue(p, new Thickness(E(t.Left), E(t.Top), E(t.Right), E(t.Bottom))); } } }
    public static void Aplica(DependencyObject o) {
        bool nuevo = Nuevo(o); var f = o as FrameworkElement; string tag = f == null ? null : f.Tag as string;
        if (tag == "pixel" || tag == "dibujo" || o is Canvas) { if (nuevo) { double z = tag == "pixel" ? Math.Round(2 * App.Zoom) / 2 : App.Zoom; f.LayoutTransform = new ScaleTransform(z, z); var m = f.Margin; f.Margin = new Thickness(E(m.Left), E(m.Top), E(m.Right), E(m.Bottom)); } return; }
        if (nuevo) {
            Mide(o); var b = o as Border; if (b != null) b.CornerRadius = new CornerRadius(E(b.CornerRadius.TopLeft));
            var g = o as Grid; if (g != null) foreach (var c in g.ColumnDefinitions) if (c.Width.IsAbsolute) c.Width = new GridLength(E(c.Width.Value)); }
        var t = o as TextBlock; if (t != null) { foreach (var i in t.Inlines) if (Nuevo(i)) Mide(i); return; } if (o is Viewbox) return;
        for (int i = 0, n = VisualTreeHelper.GetChildrenCount(o); i < n; i++) Aplica(VisualTreeHelper.GetChild(o, i)); }
}

class Interruptor : Border {
    readonly Border p; readonly double m;
    public Interruptor(double ancho, double alto) {
        m = alto * 0.13; Width = ancho; Height = alto; CornerRadius = T.R(alto / 2); VerticalAlignment = VerticalAlignment.Center; Cursor = Cursors.Hand;
        Child = p = new Border { Width = alto - 2 * m, Height = alto - 2 * m, CornerRadius = T.R(alto / 2 - m), Background = T.Texto, Margin = new Thickness(m, 0, m, 0) }; Pon(false, null); }
    public void Pon(bool si, Brush color) { Background = color ?? (si ? T.Acento : T.Apagado); p.HorizontalAlignment = si ? HorizontalAlignment.Right : HorizontalAlignment.Left; }
}

class Medidor : StackPanel {  // nombre, valor y barra
    static readonly Brush Cortes = Corta();  // tema Evangelion: la barra sale en bloques
    static Brush Corta() { var b = new DrawingBrush(new GeometryDrawing(T.B("#0B0607"), null, new RectangleGeometry(new Rect(4, 0, 2, 8)))) { TileMode = TileMode.Tile, Viewbox = new Rect(0, 0, 6, 8), ViewboxUnits = BrushMappingMode.Absolute, Viewport = new Rect(0, 0, 6, 8), ViewportUnits = BrushMappingMode.Absolute }; b.Freeze(); return b; }
    static readonly Dictionary<Brush, Brush> brillos = new Dictionary<Brush, Brush>();
    static Brush Brillo(Brush b) {  // tema moderno: una raya fina con su resplandor
        Brush r; if (brillos.TryGetValue(b, out r)) return r; var c = ((SolidColorBrush)b).Color; Func<byte, Color> k = a => Color.FromArgb(a, c.R, c.G, c.B); var g = new LinearGradientBrush { StartPoint = new Point(0, 0), EndPoint = new Point(0, 1) };
        foreach (var p in new[] { Tuple.Create(0.0, 0), Tuple.Create(0.36, 90), Tuple.Create(0.36, 255), Tuple.Create(0.64, 255), Tuple.Create(0.64, 90), Tuple.Create(1.0, 0) }) g.GradientStops.Add(new GradientStop(k((byte)p.Item2), p.Item1)); g.Freeze(); return brillos[b] = g; }
    readonly TextBlock v; readonly ColumnDefinition a = new ColumnDefinition(), b = new ColumnDefinition(); readonly Border lleno;
    public Medidor(string nombre, bool grande) {
        v = T.Txt("", grande ? 16 : 12, T.Texto); var n = T.Txt(nombre, 12, T.Suave);
        if (grande) { v.Margin = new Thickness(0, 1, 0, 5); Children.Add(n); Children.Add(v); }
        else { var d = new DockPanel { Margin = new Thickness(0, 0, 0, 3) }; v.HorizontalAlignment = HorizontalAlignment.Right; d.Children.Add(n); d.Children.Add(v); Children.Add(d); }
        var g = new Grid { Height = grande ? 5 : 4, Background = T.Carril }; g.ColumnDefinitions.Add(a); g.ColumnDefinitions.Add(b);
        lleno = new Border(); g.Children.Add(lleno); if (T.Mod) { g.Height = 9; g.Background = null; var via = new Border { Background = T.Carril, Height = 1, VerticalAlignment = VerticalAlignment.Center }; Grid.SetColumnSpan(via, 2); g.Children.Insert(0, via); } else if (T.Eva) { g.Height = grande ? 9 : 8; var c = new Border { Background = Cortes }; Grid.SetColumnSpan(c, 2); g.Children.Add(c); } Children.Add(g); Pon(0, ""); }
    public void Pon(double pct, string txt) {
        v.Text = txt; pct = Math.Max(0, Math.Min(100, pct)); a.Width = new GridLength(pct, GridUnitType.Star); b.Width = new GridLength(100 - pct, GridUnitType.Star);
        var k = pct >= 90 ? T.Rojo : pct >= 75 ? T.Ambar : T.Acento; lleno.Background = T.Mod ? Brillo(k) : k; }
    public static Grid Fila(params Medidor[] m) {
        var g = new Grid();
        for (int i = 0; i < m.Length; i++) { if (i > 0) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) }); g.ColumnDefinitions.Add(new ColumnDefinition()); Grid.SetColumn(m[i], i * 2); g.Children.Add(m[i]); }
        return g; }
}

class J {  // lector y escritor de JSON minimo, para no cargar bibliotecas pesadas
    readonly object o; J(object x) { o = x; }
    public static J De(object x) { return new J(x); }
    public J this[string k] { get { var d = o as Dictionary<string, object>; object v; return new J(d != null && d.TryGetValue(k, out v) ? v : null); } }
    public bool Nulo { get { return o == null; } }
    public string S { get { return o == null ? "" : o is double ? ((double)o).ToString(CultureInfo.InvariantCulture) : o.ToString(); } }
    public double N { get { return o is double ? (double)o : 0; } }
    public bool Si { get { return o is bool ? (bool)o : o is double ? (double)o != 0 : o is string ? ((string)o).Length > 0 : o != null; } }
    public IEnumerable<J> L { get { var l = o as List<object>; if (l != null) foreach (var x in l) yield return new J(x); } }
    public IEnumerable<string> Claves { get { var d = o as Dictionary<string, object>; return d == null ? new string[0] : (IEnumerable<string>)d.Keys; } }

    public static J Lee(string t) { int i = 0; var v = Valor(t, ref i); Blanco(t, ref i); if (i != t.Length) throw new FormatException("JSON con sobras"); return new J(v); }
    static void Blanco(string t, ref int i) { while (i < t.Length && (t[i] <= ' ' || t[i] == '\uFEFF')) i++; }
    static object Valor(string t, ref int i) {
        Blanco(t, ref i); if (i >= t.Length) throw new FormatException("JSON cortado"); char c = t[i];
        if (c == '{') { var d = new Dictionary<string, object>(); i++; Blanco(t, ref i); if (Es(t, ref i, '}')) return d;
            while (true) { Blanco(t, ref i); string k = Cadena(t, ref i); Blanco(t, ref i); if (!Es(t, ref i, ':')) throw new FormatException("JSON sin :"); d[k] = Valor(t, ref i); Blanco(t, ref i); if (Es(t, ref i, ',')) continue; if (Es(t, ref i, '}')) return d; throw new FormatException("JSON sin }"); } }
        if (c == '[') { var l = new List<object>(); i++; Blanco(t, ref i); if (Es(t, ref i, ']')) return l;
            while (true) { l.Add(Valor(t, ref i)); Blanco(t, ref i); if (Es(t, ref i, ',')) continue; if (Es(t, ref i, ']')) return l; throw new FormatException("JSON sin ]"); } }
        if (c == '"') return Cadena(t, ref i);
        int a = i; while (i < t.Length && ",]} \t\r\n".IndexOf(t[i]) < 0) i++; string p = t.Substring(a, i - a);
        if (p == "true") return true; if (p == "false") return false; if (p == "null") return null; return double.Parse(p, NumberStyles.Float, CultureInfo.InvariantCulture); }
    static bool Es(string t, ref int i, char c) { if (i < t.Length && t[i] == c) { i++; return true; } return false; }
    static string Cadena(string t, ref int i) {
        if (!Es(t, ref i, '"')) throw new FormatException("JSON sin comillas"); var b = new StringBuilder();
        while (i < t.Length) { char c = t[i++]; if (c == '"') return b.ToString(); if (c != '\\') { b.Append(c); continue; }
            c = t[i++]; if (c == 'u') { b.Append((char)int.Parse(t.Substring(i, 4), NumberStyles.HexNumber)); i += 4; } else b.Append(c == 'n' ? '\n' : c == 't' ? '\t' : c == 'r' ? '\r' : c == 'b' ? '\b' : c == 'f' ? '\f' : c); }
        throw new FormatException("JSON cortado"); }
    public static string Escribe(object v, string s = "") {
        if (v == null) return "null"; if (v is bool) return (bool)v ? "true" : "false";
        if (v is string) { var b = new StringBuilder("\""); foreach (char c in (string)v) if (c == '"' || c == '\\') b.Append('\\').Append(c); else if (c < ' ') b.AppendFormat("\\u{0:x4}", (int)c); else b.Append(c); return b.Append('"').ToString(); }
        var d = v as Dictionary<string, object>; string m = s + "  ";
        if (d != null) { var l = new List<string>(); foreach (var k in d) l.Add(m + Escribe(k.Key) + ": " + Escribe(k.Value, m)); return l.Count == 0 ? "{}" : "{\r\n" + string.Join(",\r\n", l) + "\r\n" + s + "}"; }
        var e = v as System.Collections.IEnumerable; if (e != null) { var l = new List<string>(); foreach (var x in e) l.Add(Escribe(x, m)); return "[" + string.Join(", ", l) + "]"; }
        return Convert.ToString(v, CultureInfo.InvariantCulture); }
}

class Ajustes {
    public bool Derecha = true, Arriba = true, Libre, Fijo, Organizar; public bool Eva { get { return Tema > 0; } } public static readonly string[] Temas = { "clasico", "evangelion", "moderno" }; public int Tema, Pantalla, Tamano = 115; public string Fondo = T.Cobre, Acento = T.Durazno;
    static string Color(string s, string otro) { return System.Text.RegularExpressions.Regex.IsMatch(s, "^#[0-9A-Fa-f]{6}$") ? s.ToUpperInvariant() : otro; }
    public List<List<string>> Columnas = new List<List<string>>();
    public HashSet<string> Apagados = new HashSet<string>(), Contraidos = new HashSet<string>();
    public Dictionary<string, Point> Puntos = new Dictionary<string, Point>();
    public Dictionary<string, object> Notas = new Dictionary<string, object>();  // lo que cada widget quiera recordar
    readonly string ruta; string guardado;
    public Ajustes(string r) {
        ruta = r;
        try {
            var j = J.Lee(File.ReadAllText(ruta));
            Derecha = j["derecha"].Si; Arriba = j["arriba"].Si; Libre = j["libre"].Si; Fijo = j["fijo"].Si; Organizar = j["organizar"].Si; Tema = Math.Max(0, Array.IndexOf(Temas, j["tema"].S)); Pantalla = (int)j["pantalla"].N; if (j["tamano"].N >= 50 && j["tamano"].N <= 200) Tamano = (int)j["tamano"].N; Fondo = Color(j["fondo"].S, Fondo); Acento = Color(j["acento"].S, Acento);
            foreach (var c in j["columnas"].L) { var l = new List<string>(); foreach (var x in c.L) l.Add(x.S); if (l.Count > 0) Columnas.Add(l); }
            foreach (var x in j["apagados"].L) Apagados.Add(x.S); foreach (var x in j["contraidos"].L) Contraidos.Add(x.S);
            foreach (var k in j["puntos"].Claves) Puntos[k] = new Point(j["puntos"][k]["x"].N, j["puntos"][k]["y"].N);
            foreach (var k in j["notas"].Claves) Notas[k] = j["notas"][k].S;
        } catch (FileNotFoundException) { } catch (Exception e) { App.Anota("ajustes", e); try { File.Copy(ruta, ruta + ".danado", true); } catch { } } }
    public string Nota(string k) { object v; return Notas.TryGetValue(k, out v) ? (string)v : ""; }
    public void Guarda() {
        var p = new Dictionary<string, object>(); foreach (var k in Puntos) p[k.Key] = new Dictionary<string, object> { { "x", Math.Round(k.Value.X) }, { "y", Math.Round(k.Value.Y) } };
        string t = J.Escribe(new Dictionary<string, object> { { "derecha", Derecha }, { "arriba", Arriba }, { "libre", Libre }, { "fijo", Fijo }, { "organizar", Organizar }, { "pantalla", Pantalla }, { "tamano", Tamano }, { "tema", Temas[Tema] }, { "fondo", Fondo }, { "acento", Acento },
            { "columnas", Columnas }, { "apagados", Apagados }, { "contraidos", Contraidos }, { "puntos", p }, { "notas", Notas } });
        if (t == guardado) return;
        try { File.WriteAllText(ruta + ".nuevo", t); if (File.Exists(ruta)) File.Replace(ruta + ".nuevo", ruta, null); else File.Move(ruta + ".nuevo", ruta); guardado = t; } catch (Exception e) { App.Anota("guardar", e); } }
}

[StructLayout(LayoutKind.Sequential)] struct RC { public int L, T, R, B; }
static class W32 {
    public delegate bool EP(IntPtr h, IntPtr l); public delegate bool EM(IntPtr m, IntPtr dc, IntPtr r, IntPtr d);
    [StructLayout(LayoutKind.Sequential)] public struct GTI { public int cb, flags; public IntPtr act, foc, cap, menu, move, caret; public RC rc; }
    [StructLayout(LayoutKind.Sequential)] public struct MI { public int cb; public RC Todo, Util; public int Flags; }
    [StructLayout(LayoutKind.Sequential)] public struct WP { public IntPtr h, tras; public int x, y, cx, cy, flags; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] public struct NID {
        public int cb; public IntPtr h; public int id, flags, msg; public IntPtr icono; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string tip; public int st, stm;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string info; public int ver; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string tit; public int nif; public Guid g; public IntPtr bi; }
    [DllImport("user32.dll")] public static extern bool EnumWindows(EP p, IntPtr l);
    [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(PT p);
    [DllImport("user32.dll", SetLastError = true)] public static extern bool LockWorkStation();
    [DllImport("user32.dll")] public static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder b, int c);
    [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h, out RC r);
    [DllImport("user32.dll")] public static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] public static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] public static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")] public static extern int GetSystemMetrics(int k);
    [DllImport("user32.dll")] public static extern bool GetGUIThreadInfo(uint t, ref GTI g);
    [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr r, EM f, IntPtr d);
    [DllImport("user32.dll")] public static extern bool GetMonitorInfo(IntPtr m, ref MI i);
    [DllImport("user32.dll")] public static extern IntPtr MonitorFromWindow(IntPtr h, int f);
    [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] public static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] public static extern bool SetWindowPos(IntPtr h, IntPtr t, int x, int y, int cx, int cy, int f);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern IntPtr FindWindow(string c, string t);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] public static extern int RegisterWindowMessage(string t);
    [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, int m, IntPtr w, IntPtr l);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] public static extern bool Shell_NotifyIcon(int m, ref NID d);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] public static extern int ExtractIconEx(string f, int i, IntPtr[] g, IntPtr[] p, int n);
    public static string Clase(IntPtr h) { var b = new StringBuilder(256); GetClassName(h, b, 256); return b.ToString(); }
    public static bool EsEscritorio(IntPtr h) { string c = Clase(h); return c == "Progman" || c == "WorkerW"; }
    public static List<MI> Pantallas() {  // la principal siempre es la primera
        var l = new List<MI>(); EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, a, b, c) => { var i = new MI { cb = Marshal.SizeOf(typeof(MI)) }; if (GetMonitorInfo(m, ref i)) { if ((i.Flags & 1) != 0) l.Insert(0, i); else l.Add(i); } return true; }, IntPtr.Zero); return l; }
    public static bool PantallaCompleta(RC pantalla) {  // hay algo a pantalla completa tapando esa pantalla
        IntPtr h = GetForegroundWindow(); if (h == IntPtr.Zero || EsEscritorio(h)) return false; RC r; GetWindowRect(h, out r);
        return r.L <= pantalla.L && r.T <= pantalla.T && r.R >= pantalla.R && r.B >= pantalla.B; }
}
