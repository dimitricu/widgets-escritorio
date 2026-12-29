// Accesos: iconos sueltos sin fondo (Google Drive, papelera, bloquear y apagar) en una sola linea.
using System; using System.Diagnostics; using System.IO; using System.Linq; using System.Runtime.InteropServices; using System.Threading;
using System.Windows; using System.Windows.Controls; using System.Windows.Media; using System.Windows.Media.Effects;

class Accesos : Modulo {
    [StructLayout(LayoutKind.Sequential)] struct Info { public int cb; public long Bytes, Cuantos; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct Op { public IntPtr h; public int que; public string de, a; public ushort modo; public int cancelado; public IntPtr m; public string t; }
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SHQueryRecycleBin(string raiz, ref Info i);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SHEmptyRecycleBin(IntPtr h, string raiz, int modo);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SHFileOperation(ref Op o);
    public static Action<string> Hace = Real;  // las pruebas lo cambian para no apagar ni vaciar nada
    static readonly Brush Nada = T.B("#01000000"), Sobre = T.B("#66000000");  // Nada: invisible, pero recibe el raton
    static Brush Placa { get { var c = ((SolidColorBrush)T.Oscuro).Color; return T.B(string.Format("#D9{0:X2}{1:X2}{2:X2}", c.R, c.G, c.B)); } }
    long bytes, cuantos; int cuenta, abierto; volatile bool ocupado; bool menu, hayDrive; DateTime limite; Border bote;
    public Accesos() { Id = "accesos"; Nombre = "Accesos"; }
    public override bool Abajo { get { return true; } }

    static void Real(string que) {
        if (que == "bloquear") { if (!W32.LockWorkStation()) throw new System.ComponentModel.Win32Exception(); }
        else if (que == "abrir") Process.Start("explorer.exe", "shell:RecycleBinFolder").Dispose();
        else if (que == "drive") Abre(CarpetaDrive());
        else if (que == "vaciar") { int r = SHEmptyRecycleBin(IntPtr.Zero, null, 7); if (r != 0 && r != unchecked((int)0x8000FFFF)) Marshal.ThrowExceptionForHR(r); }
        // con /t 0 y sin /f no se fuerza el cierre: Windows avisa si un programa tiene algo sin guardar
        else Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "shutdown.exe"), que == "apagar" ? "/s /t 0" : "/r /t 0") { UseShellExecute = false, CreateNoWindow = true }).Dispose(); }

    static string Programa() { return Edicion.Carpetas != null && File.Exists(Edicion.Carpetas) ? Edicion.Carpetas : "explorer.exe"; }
    static void Abre(string c) {  // si el programa elegido ya no esta o no arranca, el Explorador de siempre
        string p = Programa(); try { using (Process.Start(p, "\"" + c + "\"")) { } } catch (System.ComponentModel.Win32Exception) { if (p == "explorer.exe") throw; using (Process.Start("explorer.exe", "\"" + c + "\"")) { } } }
    static string CarpetaDrive() {  // Drive la guarda en la PC (modo espejo); en modo en linea crea una unidad propia
        var r = new System.Collections.Generic.List<string> { Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) };
        foreach (var d in DriveInfo.GetDrives()) try { if (d.DriveType == DriveType.Fixed && d.IsReady && d.VolumeLabel.StartsWith("Google Drive")) r.Add(d.RootDirectory.FullName); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        return r.SelectMany(b => new[] { "My Drive", "Mi unidad" }.Select(n => Path.Combine(b, n))).Concat(r.Skip(1)).FirstOrDefault(Directory.Exists); }
    void AbreDrive() { if (CarpetaDrive() == null) Menu("No encuentro Google Drive", () => { }, null, null); else Hace("drive"); }

    protected override void Construir() {
        Marco.Background = null; Marco.BorderThickness = Marco.Padding = Cuerpo.Margin = new Thickness(0); Titulo.Visibility = Visibility.Collapsed; Botones.Height = 44; Botones.Background = Nada; Iconos(); }
    void Recibe() {  // solo el bote acepta archivos: soltarlos en otro icono no borra nada
        var b = bote; b.AllowDrop = true; b.DragOver += (s, e) => { bool si = Sirven(e.Data).Length > 0; e.Effects = si ? DragDropEffects.Move : DragDropEffects.None; e.Handled = true; if (si) b.Background = T.Acento; };
        b.DragLeave += (s, e) => b.Background = Nada;
        // se responde "None" para que el Explorador no borre tambien por su cuenta
        b.Drop += (s, e) => { var l = Sirven(e.Data); e.Effects = DragDropEffects.None; e.Handled = true; b.Background = Nada; if (l.Length > 0) Aparte(() => Borra(l)); }; }
    void Limpia() { Botones.Children.Clear(); DockPanel.SetDock(Botones, App.A.Derecha ? Dock.Right : Dock.Left); }
    void Iconos() {
        menu = false; Limpia(); if (hayDrive) Icono(0xE8B7, "Google Drive", AbreDrive).Child = Drive(); bote = Icono(0xE74D, "", MenuPapelera); Letrero(); Recibe();
        Icono(0xE72E, "Bloquear", () => Hace("bloquear")); Icono(0xE7E8, "Apagar o reiniciar", () => Menu("Apagar", () => Hace("apagar"), "Reiniciar", () => Hace("reiniciar"))); }
    static readonly Effect Sombra = Congela(new DropShadowEffect { BlurRadius = 5, ShadowDepth = 1, Opacity = 0.75 });
    static Effect Congela(Effect e) { e.Freeze(); return e; }
    static FrameworkElement Dibujo(int codigo) { var i = T.Ico(codigo, 20, T.Trazo); i.HorizontalAlignment = HorizontalAlignment.Center; i.Effect = Sombra; return i; }
    static FrameworkElement Drive() {  // el triangulo de Drive, en linea como los demas
        var c = new Canvas { Width = 20, Height = 20, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Effect = Sombra };
        c.Children.Add(new System.Windows.Shapes.Path { Data = Geometry.Parse("M7.2,2.2 H12.8 L19,12.8 L16.2,17.7 H3.8 L1,12.8 Z M10,7.1 L13.3,12.8 H6.7 Z M10,7.1 L7.2,2.2 M13.3,12.8 H19 M6.7,12.8 L3.8,17.7"), Stroke = T.Trazo, StrokeThickness = 1.2, StrokeLineJoin = PenLineJoin.Round }); return c; }
    static FrameworkElement Lleno() {  // el mismo bote vacio, sin el asa de la tapa y con basura que se asoma
        var g = new Grid { Tag = "dibujo", Width = 20, Height = 20, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Effect = Sombra };
        var bote = T.Ico(0xE74D, 20, T.Trazo); bote.Clip = new RectangleGeometry(new Rect(0, 2, 20, 18)); g.Children.Add(bote); var c = new Canvas(); g.Children.Add(c);
        c.Children.Add(new System.Windows.Shapes.Path { Data = Geometry.Parse("M4,2.6 L3.4,-0.8 L6.6,-2.2 L8.3,0.4 M7.4,2.6 L9.6,-4.4 L13.4,-3.2 L11.9,1.6 M12.6,-0.6 L16.2,-0.4 L15.8,2.6"), Stroke = T.Trazo, StrokeThickness = 1.2, StrokeLineJoin = PenLineJoin.Round, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round }); return g; }
    void Letrero() { bote.Child = cuantos == 0 ? Dibujo(0xE74D) : Lleno(); bote.ToolTip = cuantos == 0 ? "Papelera vacía" : "Papelera: " + (cuantos == 1 ? "1 elemento" : cuantos + " elementos") + ", " + Tam(bytes); }
    void MenuPapelera() { if (cuantos == 0) Menu("Abrir", () => Hace("abrir"), null, null); else Menu("Abrir", () => Hace("abrir"), "Vaciar " + Tam(bytes), () => Menu("Vaciar para siempre", () => Aparte(() => Hace("vaciar")), null, null)); }
    Border Icono(int codigo, string nombre, Action a) {
        var b = new Border { Width = 44, Height = 44, CornerRadius = T.R(10), Background = Nada, Child = Dibujo(codigo), ToolTip = nombre, Margin = new Thickness(Botones.Children.Count == 0 ? 0 : 6, 0, 0, 0) };
        b.MouseEnter += (s, e) => b.Background = Sobre; b.MouseLeave += (s, e) => b.Background = Nada; T.Clic(b, a); Botones.Children.Add(b); return b; }
    void Menu(string t1, Action a1, string t2, Action a2) {  // las opciones ocupan el lugar de los iconos; la X las cierra
        menu = true; abierto = Environment.TickCount; limite = DateTime.Now.AddSeconds(8); Limpia(); Opcion(t1, a1); if (t2 != null) Opcion(t2, a2); Opcion(null, () => { }); }
    void Opcion(string t, Action a) {
        var x = t == null ? T.Ico(0xE8BB, 11, T.Texto) : T.Txt(t, 13.5, T.Texto); x.VerticalAlignment = VerticalAlignment.Center; x.HorizontalAlignment = HorizontalAlignment.Center;
        var b = new Border { Height = 36, MinWidth = 36, CornerRadius = T.R(10), Background = Placa, Padding = new Thickness(t == null ? 0 : 14, 0, t == null ? 0 : 14, 1), Child = x, Margin = new Thickness(Botones.Children.Count == 0 ? 0 : 6, 0, 0, 0) };
        b.MouseEnter += (s, e) => b.Background = T.BotonSobre; b.MouseLeave += (s, e) => b.Background = Placa;
        T.Clic(b, () => { if (Environment.TickCount - abierto < 450) return; Iconos(); a(); }); Botones.Children.Add(b); }  // el segundo clic de un doble clic no elige nada

    static string[] Sirven(IDataObject d) { var l = d.GetDataPresent(DataFormats.FileDrop) ? d.GetData(DataFormats.FileDrop) as string[] : null; return l == null || l.Any(f => Path.GetPathRoot(f).TrimEnd('\\') == f.TrimEnd('\\')) ? new string[0] : l; }  // nunca una unidad entera
    static void Borra(string[] l) {  // a la papelera, sin preguntar; Windows avisa si algo no cabe y se borraria del todo
        var o = new Op { que = 3, de = string.Join("\0", l) + "\0\0", modo = 0x4050 }; int r = SHFileOperation(ref o); if (r != 0 && o.cancelado == 0) throw new IOException("Papelera: codigo " + r); }
    public override void Iniciar() { Aparte(null); }
    public override void Tic() { if (menu && DateTime.Now > limite) Iconos(); if (++cuenta % 5 == 0) Aparte(null); if ((DockPanel.GetDock(Botones) == Dock.Right) != App.A.Derecha) Iconos(); }
    void Aparte(Action a) {  // en otro hilo: con muchos archivos Windows puede tardar
        if (a == null && ocupado) return; ocupado = true;
        var h = new Thread(() => { if (a != null) App.Seguro(Id, a); var i = new Info { cb = Marshal.SizeOf(typeof(Info)) }; int r = SHQueryRecycleBin(null, ref i); bool dr = CarpetaDrive() != null; ocupado = false;
            App.EnVentana(this, () => { if (dr != hayDrive && !menu) { hayDrive = dr; Iconos(); } });  // sin Drive instalado no se muestra su icono
            if (r == 0) App.EnVentana(this, () => { if (i.Bytes == bytes && i.Cuantos == cuantos) return; bytes = i.Bytes; cuantos = i.Cuantos; Letrero(); }); }) { IsBackground = true }; h.SetApartmentState(ApartmentState.STA); h.Start(); }
    static string Tam(long b) { return b < 1048576 ? Math.Ceiling(b / 1024.0) + " KB" : b < 1073741824 ? Math.Round(b / 1048576.0) + " MB" : (b / 1073741824.0).ToString("0.0") + " GB"; }
}
