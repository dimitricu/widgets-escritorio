// El programa: crea los widgets, los acomoda y los activa o desactiva.
using System; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Linq; using System.Runtime.InteropServices; using System.Threading;
using System.Windows; using System.Windows.Controls; using System.Windows.Input; using System.Windows.Interop; using System.Windows.Media; using System.Windows.Media.Imaging; using System.Windows.Threading;

abstract class Modulo {  // un widget: heredar de aqui, llenar Construir y anotarlo en Edicion.cs
    public string Id, Nombre, Kanji = ""; public Window V; public bool Vivo; public Point Lugar;
    protected StackPanel Cuerpo, Botones; protected TextBlock Titulo; protected Border Marco; TextBlock flecha, resumen, kanji; Alarma alarma; string motivo;
    protected virtual UIElement Logo() { return null; }
    protected abstract void Construir();
    public virtual void Iniciar() { }      // empieza a leer datos
    public virtual void Detener() { }      // suelta todo al desactivarlo
    public virtual void Repinta() { }      // vuelve a poner los datos tras cambiar de color o tamano
    public virtual void Recarga() { }      // vuelve a leer sus conexiones tras cambiarlas en el panel
    public virtual void Tic() { }          // cada segundo
    public virtual IEnumerable<Tronco> Enlaces() { return new Tronco[0]; }  // lo que muestra en el widget Sinapsis
    public virtual Sincronia Ondas { get { return null; } }  // las ondas se pliegan si la columna se queda sin espacio
    public bool EnAlarma { get { return motivo != null; } }
    public virtual bool Mostrar { get { return true; } }
    public virtual void Quieto() { if (Ondas != null) Ondas.Quieta(); }  // con algo a pantalla completa se detiene lo que se mueve
    public virtual bool Abajo { get { return false; } }  // al final de su columna, se pega al borde de abajo
    public bool Contraido { get { return App.A.Contraidos.Contains(Id); } }

    public void Crear() {
        V = new Window { Title = Nombre, Width = App.Ancho, SizeToContent = SizeToContent.Height, WindowStyle = WindowStyle.None, AllowsTransparency = true, Background = Brushes.Transparent, ResizeMode = ResizeMode.NoResize,
            ShowInTaskbar = false, ShowActivated = false, FontFamily = T.Letra, FontStretch = T.Estira, Foreground = T.Texto, UseLayoutRounding = true, WindowStartupLocation = WindowStartupLocation.Manual, Left = -9000, Top = 0 };
        TextOptions.SetTextFormattingMode(V, TextFormattingMode.Display);
        var cab = new DockPanel { Background = Brushes.Transparent }; Botones = T.Al(new StackPanel { Orientation = Orientation.Horizontal }, Dock.Right);
        flecha = T.Ico(0xE70E, 10, T.Suave); flecha.Padding = new Thickness(8, 6, 0, 6); T.Clic(flecha, () => { if (!App.A.Contraidos.Remove(Id)) App.A.Contraidos.Add(Id); Pliega(); App.A.Guarda(); });
        Botones.Children.Add(flecha); cab.Children.Add(Botones);
        var l = Logo(); if (l != null) { ((FrameworkElement)l).Margin = new Thickness(0, 0, 8, 0); cab.Children.Add(l); }
        Titulo = T.Txt(T.May(Nombre), T.Mod ? 14 : 15, T.Cabeza, true); Titulo.VerticalAlignment = VerticalAlignment.Center; cab.Children.Add(Titulo); kanji = null; alarma = null;
        if (T.Eva && Kanji != "") { kanji = T.Txt(Kanji, 12, T.Mod ? T.Tenue : T.Borde, true); kanji.FontFamily = Dib.Kanji; kanji.Margin = new Thickness(9, 1, 0, 0); kanji.VerticalAlignment = VerticalAlignment.Center; cab.Children.Add(kanji); }
        resumen = T.Txt("", 12, T.Suave); resumen.HorizontalAlignment = HorizontalAlignment.Right; resumen.VerticalAlignment = VerticalAlignment.Center; resumen.Margin = new Thickness(10, 1, 0, 0); cab.Children.Add(resumen);
        Cuerpo = new StackPanel { Margin = new Thickness(0, 6, 0, 0) }; var todo = new StackPanel(); todo.Children.Add(cab); todo.Children.Add(Cuerpo);
        Marco = new Border { Background = T.Fondo, CornerRadius = T.R(16), BorderBrush = T.Borde, BorderThickness = new Thickness(1), Padding = new Thickness(14, 10, 14, 12), Child = todo };
        if (T.Eva) {  // la alarma tapa la parte de arriba, sin ocupar sitio: asi nada se mueve. Los clics la atraviesan
            var capas = new Grid(); Marco.Child = capas; capas.Children.Add(todo); capas.Children.Add(alarma = new Alarma { Height = 0, Margin = new Thickness(-14, -10, -14, -12), VerticalAlignment = VerticalAlignment.Top, IsHitTestVisible = false, Visibility = Visibility.Collapsed }); Marco.SizeChanged += (s, e) => Cubre(); }
        V.Content = Marco; Construir(); if (T.Mod && Marco.Background != null) ((Grid)Marco.Child).Children.Add(Grano.Capa(new Thickness(-14, -10, -14, -12))); Alerta(); Pliega(); if (App.Zoom != 1) { Tamano.Aplica(Marco); Marco.LayoutUpdated += (s, e) => { if (Vivo) Tamano.Aplica(Marco); }; }  // tambien a lo que se agregue despues
        V.SourceInitialized += (s, e) => { var h = new WindowInteropHelper(V).Handle; W32.SetWindowLong(h, -20, W32.GetWindowLong(h, -20) | 0x80); HwndSource.FromHwnd(h).AddHook(AlFondo); };  // fuera de Alt+Tab
        V.SizeChanged += (s, e) => App.Pide(); V.MouseLeftButtonDown += (s, e) => App.Arrastra(this);
        V.MouseRightButtonUp += (s, e) => { e.Handled = true; App.Seguro("panel", App.AbrePanel); }; }
    IntPtr AlFondo(IntPtr h, int m, IntPtr w, IntPtr l, ref bool hecho) {  // siempre detras de las demas ventanas
        if (m == 0x46 && !App.Captura) { var p = (W32.WP)Marshal.PtrToStructure(l, typeof(W32.WP)); if ((p.flags & 4) == 0) { p.tras = new IntPtr(1); Marshal.StructureToPtr(p, l, false); } } return IntPtr.Zero; }
    public void Pliega() { bool c = Contraido; Cuerpo.Visibility = c ? Visibility.Collapsed : Visibility.Visible; resumen.Visibility = c ? Visibility.Visible : Visibility.Collapsed; if (kanji != null) kanji.Visibility = c ? Visibility.Collapsed : Visibility.Visible; flecha.Text = ((char)(c ? 0xE70D : 0xE70E)).ToString(); flecha.ToolTip = c ? "Expandir" : "Contraer"; }
    protected void Resume(string t, Brush c) { resumen.Text = t; resumen.Foreground = c; }  // lo que se lee con el widget contraido
    protected void Emergencia(string t) { if (t == motivo) return; motivo = t; Alerta(); }  // con el tema Evangelion enciende la alarma; null la apaga
    void Alerta() { if (alarma == null) return; bool si = motivo != null; alarma.Visibility = si ? Visibility.Visible : Visibility.Collapsed; if (si) { alarma.Pon(motivo, Nombre); Cubre(); } Marco.BorderBrush = si ? T.Rojo : T.Borde; Titulo.Foreground = si ? T.Rojo : T.Cabeza; }
    public void Parpadea() { if (alarma != null && motivo != null) { Cubre(); alarma.Parpadea(); } }
    protected virtual FrameworkElement Tope { get { return Cuerpo; } }  // lo primero que la alarma deja a la vista
    void Cubre() {
        if (alarma == null || motivo == null || !Marco.IsLoaded || Marco.ActualHeight < 10) return; double b = Marco.BorderThickness.Top, todo = Marco.ActualHeight - 2 * b, h = todo; var t = Tope;
        if (!Contraido && t != null && t.IsVisible) h = Math.Min(todo, Math.Floor(t.TranslatePoint(new Point(0, 0), Marco).Y - b - 3 * App.Zoom)); if (h > 0 && alarma.Height != h) alarma.Height = h; }
}

static class App {
    public const double Hueco = 12, Orilla = 20; public static double Zoom { get { return A.Tamano / 100.0; } } public static double Ancho { get { return Math.Round(316 * Zoom); } }
    public static readonly string Dir = AppDomain.CurrentDomain.BaseDirectory;
    public static string Datos = Dir, Simular = ""; public static bool Captura, Pausa; public static Ajustes A; public static List<Modulo> Mods = new List<Modulo>();
    public static Dispatcher Hilo; static double escala = 1; public static double Escala { get { return escala; } } static HwndSource oculto; static Panel_ panel; static PanelConexiones conexiones; static int msgBarra, cuenta; static bool pedido; static Modulo mueve; static W32.NID icono; static RC utilAntes; static readonly DateTime arranque = DateTime.Now;
    static IntPtr imagenIcono;

    [STAThread] static int Main(string[] a) {
        string captura = null; int espera = 14; bool probando = false;
        for (int i = 0; i < a.Length; i++) { if (a[i] == "--captura") captura = a[++i]; else if (a[i] == "--espera") espera = int.Parse(a[++i]); else if (a[i] == "--simular") Simular = a[++i]; else if (a[i] == "--datos") { Datos = a[++i]; probando = true; } }
        Captura = captura != null; bool nuevo; var candado = new Mutex(true, probando ? "WidgetsPrueba" + Path.GetFileName(Datos) : "WidgetsEscritorio", out nuevo);
        var otro = nuevo ? IntPtr.Zero : W32.FindWindow(null, "WidgetsEscritorioCentro");
        if (a.Contains("--salir")) { otro = W32.FindWindow(null, "WidgetsEscritorioCentro"); if (otro != IntPtr.Zero) W32.PostMessage(otro, 0x8002, IntPtr.Zero, IntPtr.Zero); return 0; }
        if (!nuevo) { if (a.Contains("--reinicio")) { try { nuevo = candado.WaitOne(15000); } catch (AbandonedMutexException) { nuevo = true; } } if (!nuevo) { if (otro != IntPtr.Zero) W32.PostMessage(otro, 0x8003, IntPtr.Zero, IntPtr.Zero); return 0; } }
        AppDomain.CurrentDomain.UnhandledException += (s, e) => {  // ultimo recurso: se vuelve a abrir solo
            Anota("fatal", e.ExceptionObject as Exception);
            if (!Captura && (DateTime.Now - arranque).TotalSeconds > 60) try { Process.Start(Process.GetCurrentProcess().MainModule.FileName, "--reinicio"); } catch { }
            Environment.Exit(1); };
        RenderOptions.ProcessRenderMode = RenderMode.SoftwareOnly;  // sin tarjeta grafica: son ventanas quietas y ahorra memoria
        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown }; Hilo = app.Dispatcher; SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(Hilo));
        app.DispatcherUnhandledException += (s, e) => { Anota("ventana", e.Exception); e.Handled = true; };
        bool primera = !File.Exists(Path.Combine(Datos, "ajustes.json")); A = new Ajustes(Path.Combine(Datos, "ajustes.json")); Pinta(); Conexion.Carga(Path.Combine(Datos, "conexiones.json")); foreach (var f in Edicion.Widgets) Mods.Add(f()); foreach (var w in Conexion.Propios()) Mods.Add(new Propio(w));
        Completa();
        oculto = new HwndSource(new HwndSourceParameters("WidgetsEscritorioCentro") { WindowStyle = unchecked((int)0x80000000), ExtendedWindowStyle = 0x80, Width = 0, Height = 0, PositionX = -9000, PositionY = 0 });
        escala = oculto.CompositionTarget.TransformToDevice.M11; oculto.AddHook(Mensajes); msgBarra = W32.RegisterWindowMessage("TaskbarCreated"); if (!probando && !Captura) PonIcono();
        foreach (var m in Mods) if (!A.Apagados.Contains(m.Id)) Enciende(m);
        var reloj = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) }; reloj.Tick += (s, e) => Late(); reloj.Start();
        if (!probando && !Captura) Organizador.Arranca();
        if (primera && !probando && !Captura) { A.Guarda(); Hilo.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => Seguro("panel", AbrePanel))); }  // la primera vez se presenta solo
        if (Captura) { var fin = new DispatcherTimer { Interval = TimeSpan.FromSeconds(espera) }; fin.Tick += (s, e) => { fin.Stop(); try { Foto(captura); } finally { Sal(); } }; fin.Start(); }
#if PRUEBA
        Autoprueba.Corre();
#endif
        app.Run(); return 0; }

    static void Completa() {  // columnas de fabrica y widgets que aun no estan en ninguna
        foreach (var c in A.Columnas) c.RemoveAll(id => Mod(id) == null); A.Columnas.RemoveAll(c => c.Count == 0);
        if (A.Columnas.Count == 0) foreach (var c in Edicion.Orden) A.Columnas.Add(c.ToList());
        foreach (var m in Mods) if (!A.Columnas.Any(c => c.Contains(m.Id))) {
            int k = Array.FindIndex(Edicion.Orden, c => c.Contains(m.Id)); if (k < 0) { int p = A.Columnas[0].FindIndex(id => Mod(id).Abajo); A.Columnas[0].Insert(p < 0 ? A.Columnas[0].Count : p, m.Id); continue; }  // los creados desde Conexiones
            var sigue = Edicion.Orden[k].SkipWhile(id => id != m.Id).ToList(); var col = A.Columnas[Math.Min(A.Columnas.Count - 1, k)];
            int i = col.FindIndex(id => sigue.Contains(id)); if (i < 0) col.Add(m.Id); else col.Insert(i, m.Id); } }
    public static void Anota(string donde, Exception e) {
        try { string f = Path.Combine(Datos, "errores.txt"); if (File.Exists(f) && new FileInfo(f).Length > 100000) File.Delete(f); File.AppendAllText(f, DateTime.Now.ToString("s") + " [" + donde + "] " + e + "\r\n"); } catch { } }
    public static void Seguro(string donde, Action a) { try { a(); } catch (Exception e) { Anota(donde, e); } }  // la falla de un widget no afecta a los demas
    public static void EnVentana(Modulo m, Action a) { Hilo.BeginInvoke(DispatcherPriority.Background, new Action(() => { if (m.Vivo) Seguro(m.Id, a); })); }

    public static void Enciende(Modulo m) { Seguro(m.Id, () => { m.Crear(); m.Vivo = true; m.Iniciar(); if (m.Mostrar) m.V.Show(); }); Pide(); }
    public static void Apaga(Modulo m) { m.Vivo = false; Seguro(m.Id, m.Detener); if (m.V != null) { m.V.Close(); m.V = null; } Pide(); }
    public static void Cambia(Modulo m) { if (m.Vivo) { A.Apagados.Add(m.Id); Apaga(m); } else { A.Apagados.Remove(m.Id); Enciende(m); } A.Guarda(); }
    public static bool PonConexiones(List<Conexion> l) {  // solo se reinician los widgets que cambiaron
        var antes = Conexion.Lista; var viejos = Conexion.Propios(); var firma = viejos.Concat(new[] { Conexion.Fijo }).Where(w => w != null).ToDictionary(w => w, w => Conexion.Firma(w));
        Conexion.Lista = l; if (!Conexion.Guarda()) { Conexion.Lista = antes; return false; } var nuevos = Conexion.Propios();
        foreach (var w in viejos.Except(nuevos)) { var m = Mod(Propio.IdDe(w)); if (m.Vivo) Apaga(m); Mods.Remove(m); A.Apagados.Remove(m.Id); A.Contraidos.Remove(m.Id); A.Puntos.Remove(m.Id); }
        foreach (var w in firma.Keys.Where(w => (w == Conexion.Fijo || nuevos.Contains(w)) && Conexion.Firma(w) != firma[w])) { var m = Mod(w == Conexion.Fijo ? "servidor" : Propio.IdDe(w)); bool v = m.Vivo; if (v) Apaga(m); m.Recarga(); if (v) Enciende(m); }
        var otros = nuevos.Except(viejos).Select(w => (Modulo)new Propio(w)).ToList(); Mods.AddRange(otros); Completa(); foreach (var m in otros) Enciende(m); Ajusta(); if (panel != null) panel.Refresca(); return true; }
    static void Late() {
        cuenta++; if (!Captura && icono.cb != 0) Seguro("actualizar", Actualizar.Tic); var p = Pantalla(); if (cuenta % 2 == 0) Pausa = W32.PantallaCompleta(p.Todo) && !Captura;
        if (cuenta % 5 == 0 && (p.Util.L != utilAntes.L || p.Util.T != utilAntes.T || p.Util.R != utilAntes.R || p.Util.B != utilAntes.B)) Pide();
        if (Pausa) { foreach (var m in Mods) if (m.Vivo) m.Quieto(); return; }  // con un juego o video encima no se redibuja nada
        foreach (var m in Mods) if (m.Vivo) { Seguro(m.Id, m.Tic); m.Parpadea(); if (m.Mostrar != m.V.IsVisible) { if (m.Mostrar) m.V.Show(); else m.V.Hide(); Pide(); } } }

    // ---- Acomodo ----
    static W32.MI Pantalla() { var l = W32.Pantallas(); if (l.Count == 0) return new W32.MI { Todo = new RC { R = 1920, B = 1080 }, Util = new RC { R = 1920, B = 1080 } }; return l[A.Pantalla >= 0 && A.Pantalla < l.Count ? A.Pantalla : 0]; }
    static Rect Zona() { var u = Pantalla().Util; utilAntes = u; return new Rect(u.L / escala, u.T / escala, (u.R - u.L) / escala, (u.B - u.T) / escala); }
    public static double AltoUtil { get { return Zona().Height / Zoom; } }
    static bool Visto(Modulo m) { return m != null && m.Vivo && m.V.IsVisible; }
    static Modulo Mod(string id) { return Mods.Find(m => m.Id == id); }
    static List<List<string>> Usadas() { return A.Columnas.Where(c => c.Any(id => { var m = Mod(id); return m != null && m.Vivo; })).ToList(); }
    static double X(Rect z, int k) { return A.Derecha ? z.Right - Orilla - Ancho - k * (Ancho + Hueco) : z.Left + Orilla + k * (Ancho + Hueco); }
    public static void Pide() { if (pedido) return; pedido = true; Hilo.BeginInvoke(DispatcherPriority.Loaded, new Action(() => { pedido = false; Seguro("acomodo", Acomoda); })); }
    static void Pon(Modulo m, double x, double y) { m.Lugar = new Point(x, y); if (m == mueve) return; if (m.V.Left != x) m.V.Left = x; if (m.V.Top != y) m.V.Top = y; }
    static void Acomoda() {
        var z = Zona();
        if (A.Libre) foreach (var m in Mods.Where(Visto)) {
            Point p; if (!A.Puntos.TryGetValue(m.Id, out p)) A.Puntos[m.Id] = p = m.Lugar;
            Pon(m, Math.Max(z.Left, Math.Min(p.X, z.Right - Ancho)), Math.Max(z.Top, Math.Min(p.Y, Math.Max(z.Top, z.Bottom - m.V.ActualHeight)))); }
        else {
            var cols = Usadas().Select(c => c.Select(Mod).Where(Visto).ToList()).ToList();
            if (A.Eva) foreach (var c in cols) {  // una alarma ocupa espacio: antes de mover widgets se esconden las ondas de los que estan bien
                Func<Modulo, bool> tiene = m => m.Ondas != null && !m.Contraido; double falta = c.Sum(m => m.V.ActualHeight + Hueco + (tiene(m) && m.Ondas.Plegada ? m.Ondas.Alto : 0)) - Hueco - (z.Height - 2 * Hueco);
                foreach (var m in c.Where(tiene).Reverse().OrderBy(m => m.EnAlarma)) { double alto = m.Ondas.Alto; bool si = falta > 0 && alto > 0; m.Ondas.Plegada = si; if (si) falta -= alto; } }
            for (int k = 0; k < cols.Count; k++) {  // lo que no cabe en una columna pasa a la siguiente
                double alto = 0; int n = 0; while (n < cols[k].Count && (n == 0 || alto + cols[k][n].V.ActualHeight <= z.Height - 2 * Hueco)) alto += cols[k][n++].V.ActualHeight + Hueco;
                if (n < cols[k].Count) { if (k + 1 == cols.Count) cols.Add(new List<Modulo>()); cols[k + 1].AddRange(cols[k].Skip(n)); cols[k].RemoveRange(n, cols[k].Count - n); }
                double libre = z.Height - (alto - Hueco), y = A.Arriba ? z.Top + Math.Min(Orilla, libre / 2) : z.Bottom - (alto - Hueco) - Math.Min(Orilla, libre / 2);
                int pie = cols[k].Count; double altoPie = -Hueco; if (A.Arriba) while (pie > 0 && cols[k][pie - 1].Abajo) altoPie += cols[k][--pie].V.ActualHeight + Hueco;
                for (int i = 0; i < cols[k].Count; i++) { var m = cols[k][i]; if (i == pie) y = Math.Max(y, z.Bottom - Math.Min(Orilla, libre / 2) - altoPie); Pon(m, X(z, k), Math.Round(y)); y += m.V.ActualHeight + Hueco; } } }
        // un widget escondido (sin avisos, por ejemplo) guarda su columna para que no caigan archivos ahi
        var usadas = Usadas(); Organizador.Reservas = Mods.Where(m => m.Vivo && !Visto(m)).Select(m => { Point p; double x = A.Libre ? (A.Puntos.TryGetValue(m.Id, out p) ? p.X : m.Lugar.X) : X(z, usadas.FindIndex(c => c.Contains(m.Id))); return new System.Drawing.Rectangle((int)(x * escala), 0, (int)(Ancho * escala), 1); }).ToArray();
        Organizador.Propios = Mods.Where(Visto).Select(m => new System.Drawing.Rectangle((int)(m.Lugar.X * escala), (int)(m.Lugar.Y * escala), (int)(Ancho * escala), (int)(m.V.ActualHeight * escala))).ToArray(); }

    public static void Arrastra(Modulo m) {
        if (A.Fijo || mueve != null) return; mueve = m; EventHandler f = (s, e) => { if (!A.Libre) Reordena(m); }; m.V.LocationChanged += f;
        try { m.V.DragMove(); } catch (InvalidOperationException) { } finally { m.V.LocationChanged -= f; mueve = null; }
        if (A.Libre) A.Puntos[m.Id] = Iman(m); Acomoda(); A.Guarda(); if (panel != null) panel.Refresca(); }
    static void Reordena(Modulo m) {
        var z = Zona(); double cx = m.V.Left + Ancho / 2, cy = m.V.Top + 30; if (Math.Abs(m.V.Left - m.Lugar.X) < 30 && Math.Abs(m.V.Top - m.Lugar.Y) < 30) return;
        string antes = Firma(); foreach (var c in A.Columnas) c.Remove(m.Id); A.Columnas.RemoveAll(c => c.Count == 0);
        var cols = Usadas(); int k = (int)Math.Round(((A.Derecha ? z.Right - Orilla - Ancho / 2 - cx : cx - z.Left - Orilla - Ancho / 2)) / (Ancho + Hueco)); k = Math.Max(0, Math.Min(cols.Count, k));
        if (k == cols.Count) A.Columnas.Add(new List<string> { m.Id });
        else { int i = cols[k].FindIndex(id => { var o = Mod(id); return Visto(o) && o.Lugar.Y + Math.Min(o.V.ActualHeight, m.V.ActualHeight) / 2 > cy; }); if (i < 0) cols[k].Add(m.Id); else cols[k].Insert(i, m.Id); }
        if (Firma() != antes) Acomoda(); }
    static string Firma() { return string.Join("|", A.Columnas.Select(c => string.Join(",", c))); }
    static Point Iman(Modulo m) {  // en modo libre se pega a los bordes y a los otros widgets
        var z = Zona(); double x = m.V.Left, y = m.V.Top, w = Ancho, h = m.V.ActualHeight; var xs = new List<double> { z.Left + Orilla, z.Right - Orilla - w }; var ys = new List<double> { z.Top + Orilla, z.Bottom - Orilla - h };
        foreach (var o in Mods.Where(q => q != m && Visto(q))) { double ox = o.Lugar.X, oy = o.Lugar.Y; xs.AddRange(new[] { ox, ox + w + Hueco, ox - w - Hueco }); ys.AddRange(new[] { oy, oy + o.V.ActualHeight + Hueco, oy - h - Hueco }); }
        foreach (double v in xs.OrderBy(v => Math.Abs(v - x)).Take(1)) if (Math.Abs(v - x) < 16) x = v; foreach (double v in ys.OrderBy(v => Math.Abs(v - y)).Take(1)) if (Math.Abs(v - y) < 16) y = v; return new Point(x, y); }
    public static void Sube(Modulo m, int d) {  // flechas del panel: recorre las columnas de arriba abajo
        int k = A.Columnas.FindIndex(c => c.Contains(m.Id)), i = A.Columnas[k].IndexOf(m.Id); var col = A.Columnas[k];
        if (i + d >= 0 && i + d < col.Count) { col.RemoveAt(i); col.Insert(i + d, m.Id); }
        else { if (col.Count == 1 && (k + d < 0 || k + d >= A.Columnas.Count) || k + d < 0) return; col.RemoveAt(i); if (k + d >= A.Columnas.Count) A.Columnas.Add(new List<string>()); var otra = A.Columnas[k + d]; if (d < 0) otra.Add(m.Id); else otra.Insert(0, m.Id); A.Columnas.RemoveAll(c => c.Count == 0); }
        Ajusta(); }
    public static void PonTamano(int t) { if (A.Tamano == t) return; A.Tamano = t; Rehace(); }
    public static void PonColores(string f, string a) { if (A.Fondo == f && A.Acento == a) return; A.Fondo = f; A.Acento = a; Pinta(); Rehace(); }
    public static void PonTema(int t) { if (A.Tema == t) return; A.Tema = t; Pinta(); Rehace(); }
    static void Pinta() {
        T.Usa(A.Fondo, A.Acento, A.Tema); var e = new Style(typeof(ToolTip)); e.Setters.Add(new Setter(Control.BackgroundProperty, T.Oscuro)); e.Setters.Add(new Setter(Control.ForegroundProperty, T.Texto)); e.Setters.Add(new Setter(Control.BorderBrushProperty, T.Borde));
        e.Setters.Add(new Setter(Control.FontSizeProperty, 12.0)); e.Setters.Add(new Setter(Control.PaddingProperty, new Thickness(8, 6, 8, 6))); Application.Current.Resources[typeof(ToolTip)] = e; }
    static void Rehace() {  // vuelve a dibujar cada widget sin cortar sus conexiones ni perder sus datos
        foreach (var m in Mods) if (m.Vivo) { var vieja = m.V; Seguro(m.Id, () => { m.Crear(); m.V.Left = vieja.Left; m.V.Top = vieja.Top; m.Repinta(); if (m.Mostrar) m.V.Show(); }); vieja.Close(); } Ajusta(); if (conexiones != null) conexiones.Refresca(); }
    public static void Ajusta() { A.Guarda(); Pide(); }
    public static void Restablece() { A.Columnas.Clear(); A.Puntos.Clear(); A.Contraidos.Clear(); A.Libre = false; A.Derecha = A.Arriba = true; A.Pantalla = 0; Completa(); foreach (var m in Mods) if (m.Vivo) m.Pliega(); Ajusta(); }

    // ---- Icono junto al reloj, panel y salida ----
    static void PonIcono() {
        if (imagenIcono == IntPtr.Zero) { var p = new IntPtr[1]; W32.ExtractIconEx(Process.GetCurrentProcess().MainModule.FileName, 0, null, p, 1); imagenIcono = p[0]; }
        icono = new W32.NID { cb = Marshal.SizeOf(typeof(W32.NID)), h = oculto.Handle, id = 1, flags = 7, msg = 0x8001, icono = imagenIcono, tip = "Widgets del escritorio", info = "", tit = "" }; W32.Shell_NotifyIcon(0, ref icono); }
    static IntPtr Mensajes(IntPtr h, int m, IntPtr w, IntPtr l, ref bool hecho) {
        int q = (int)(l.ToInt64() & 0xFFFF);
        if (m == 0x8001 && (q == 0x202 || q == 0x205 || q == 0x405) || m == 0x8003) Hilo.BeginInvoke(new Action(() => Seguro("panel", AbrePanel)));
        else if (m == 0x8002 || m == 0x16 && w != IntPtr.Zero) Sal();
        else if (m == 0x7E || m == 0x1A) Pide();                       // cambio la pantalla o la barra de tareas
        else if (msgBarra != 0 && m == msgBarra && icono.cb != 0) PonIcono();  // se reinicio el explorador
        return IntPtr.Zero; }
    public static void Avisa(string titulo, string texto) { if (icono.cb == 0) return; var n = icono; n.flags = 0x10; n.tit = titulo; n.info = texto; W32.Shell_NotifyIcon(1, ref n); }  // un solo aviso de Windows
    public static void RefrescaPanel() { if (panel != null) panel.Refresca(); }
    public static void AbrePanel() { if (panel == null) { panel = new Panel_(); panel.Closed += (s, e) => panel = null; panel.Show(); } var h = new WindowInteropHelper(panel).Handle; panel.Activate(); W32.SetForegroundWindow(h); }
    public static void AbreConexiones() {
        if (conexiones == null) { conexiones = new PanelConexiones(); conexiones.Closed += (s, e) => conexiones = null; if (panel != null) { double x = panel.Left - conexiones.Width - 12; conexiones.Left = x > Zona().Left ? x : panel.Left + panel.Width + 12; conexiones.Top = panel.Top; } conexiones.Show(); }
        var h = new WindowInteropHelper(conexiones).Handle; conexiones.Activate(); W32.SetForegroundWindow(h); }
    public static int Cuantas { get { return W32.Pantallas().Count; } }
    public static Rect Cerca(double w, double h) { var z = Zona(); int k = A.Libre ? 1 : Usadas().Count; double x = A.Derecha ? X(z, k) + Ancho - w : X(z, k); return new Rect(Math.Max(z.Left + 8, Math.Min(x, z.Right - w - 8)), z.Top + Orilla, w, h); }
    public static void Sal() { if (icono.cb != 0) W32.Shell_NotifyIcon(2, ref icono); foreach (var m in Mods) if (m.Vivo) { m.Vivo = false; Seguro(m.Id, m.Detener); } if (!Captura) A.Guarda(); Application.Current.Shutdown(); }

    static void Foto(string dir) {  // solo para pruebas: guarda la imagen de cada ventana y donde quedo
        Directory.CreateDirectory(dir); AbrePanel(); Hilo.Invoke(DispatcherPriority.ApplicationIdle, new Action(() => { })); var txt = new List<string>(); var z = Zona(); txt.Add("zona " + z);
        foreach (var m in Mods) { if (!Visto(m)) { txt.Add(m.Id + " oculto"); continue; } txt.Add(string.Format("{0} x={1} y={2} alto={3}", m.Id, m.V.Left, m.V.Top, m.V.ActualHeight)); Guarda(m.V, Path.Combine(dir, m.Id + ".png")); }
        Guarda(panel, Path.Combine(dir, "panel.png")); var p = Process.GetCurrentProcess(); txt.Add("memoria MB " + p.WorkingSet64 / 1048576 + " privada " + p.PrivateMemorySize64 / 1048576 + " cpu " + p.TotalProcessorTime.TotalSeconds); File.WriteAllLines(Path.Combine(dir, "lugares.txt"), txt); }
    static void Guarda(Window v, string f) { var r = new RenderTargetBitmap((int)(v.ActualWidth * 2), (int)(v.ActualHeight * 2), 192, 192, PixelFormats.Pbgra32); r.Render(v); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(r)); using (var s = File.Create(f)) e.Save(s); }
}
