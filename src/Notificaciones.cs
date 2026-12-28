// Avisos de Windows agrupados por programa. Lee y borra por la via oficial; nada se guarda en disco ni sale de esta PC.
using System; using System.Collections.Generic; using System.Diagnostics; using System.Globalization; using System.IO; using System.Linq; using System.Threading.Tasks;
using System.Windows; using System.Windows.Controls; using System.Windows.Input; using System.Windows.Media; using System.Windows.Media.Imaging;
using Windows.ApplicationModel; using Windows.UI.Notifications; using Windows.UI.Notifications.Management; using Windows.Storage.Streams; using IAsyncStatus = Windows.Foundation.AsyncStatus;

class Notificaciones : Modulo {
    class Aviso { public uint Id; public string App, Nombre, Titulo, Texto; public DateTime Fecha; public ImageSource Icono; }
    List<Aviso> avisos = new List<Aviso>(); readonly Dictionary<string, ImageSource> iconos = new Dictionary<string, ImageSource>(); readonly HashSet<string> abiertos = new HashSet<string>();
    UserNotificationListener oyente; bool permiso = true, oculto, leyendo; string firma; int cuenta, minuto = -1; DateTime confirma = DateTime.MinValue, pedida; TextBlock ojo, borrar, detalle; StackPanel lista; ScrollViewer rollo;
    static bool Prueba { get { return App.Simular == "varios" || App.Simular == "vacio" || App.Simular == "permiso"; } }
    public Notificaciones() { Id = "notificaciones"; Nombre = "Notificaciones"; }
    public override bool Mostrar { get { return avisos.Count > 0 || !permiso; } }  // sin avisos no se ve; sin permiso si, para poder decirlo
    protected override UIElement Logo() { return T.Ico(0xEA8F, 16, T.Acento); }
    protected override void Construir() {
        ojo = T.Ico(0xE7B3, 13, T.Suave); ojo.Padding = new Thickness(8, 5, 4, 5); T.Clic(ojo, () => { oculto = !oculto; App.A.Notas["avisos.oculto"] = oculto ? "si" : ""; App.A.Guarda(); Vista(); }); Botones.Children.Insert(0, ojo);
        var d = new DockPanel { Margin = new Thickness(0, 0, 0, 8) }; borrar = T.Al(T.Txt("", 12, T.Acento), Dock.Right); T.Clic(borrar, () => { if (DateTime.Now < confirma) { confirma = DateTime.MinValue; Quita(avisos.Select(a => a.Id).ToList()); } else { confirma = DateTime.Now.AddSeconds(4); Vista(); } });
        detalle = T.Txt("Leyendo", 12, T.Suave); detalle.TextWrapping = TextWrapping.Wrap; detalle.MouseLeftButtonDown += (s, e) => { if (!permiso) { e.Handled = true; Process.Start("ms-settings:privacy-notifications"); } }; d.Children.Add(borrar); d.Children.Add(detalle); Cuerpo.Children.Add(d);
        lista = new StackPanel(); rollo = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Hidden, Focusable = false, Content = lista }; Cuerpo.Children.Add(rollo); oculto = App.A.Nota("avisos.oculto") != ""; Vista(); }
    public override void Iniciar() {
        if (App.Simular == "permiso") permiso = false; if (App.Simular == "varios") Muestras(); if (!Prueba) { oyente = UserNotificationListener.Current; Lee(); } Vista(); }
    public override void Detener() { oyente = null; firma = null; avisos.Clear(); iconos.Clear(); }
    public override void Tic() {
        bool cambio = false; if (++cuenta % 2 == 0 && oyente != null) Lee();
        if (confirma != DateTime.MinValue && DateTime.Now >= confirma) { confirma = DateTime.MinValue; cambio = true; }
        if (DateTime.Now.Minute != minuto) { minuto = DateTime.Now.Minute; cambio = true; }  // para que avance el "hace cuanto"
        if (cambio) Vista(); }
    async void Lee() {
        if (leyendo && (DateTime.Now - pedida).TotalSeconds < 30) return; leyendo = true; pedida = DateTime.Now;
        try {
            bool ok = oyente.GetAccessStatus() == UserNotificationListenerAccessStatus.Allowed; if (ok != permiso) { permiso = ok; if (!ok) { avisos.Clear(); firma = null; } Vista(); } if (!ok) return;
            var r = (await Tarea(oyente.GetNotificationsAsync(NotificationKinds.Toast))).ToList(); if (!Vivo) return; string f = string.Join(",", r.Select(n => n.Id + "/" + n.CreationTime.Ticks)); if (f == firma) return;
            var l = new List<Aviso>(); foreach (var n in r) { var a = await Convierte(n); if (a != null) l.Add(a); } if (!Vivo) return; avisos = l; firma = f; Vista();
        } catch (Exception e) { App.Anota(Id, e); } finally { leyendo = false; } }
    async Task<Aviso> Convierte(UserNotification n) {
        try {
            string id = "", nom = ""; AppInfo info = null; try { info = n.AppInfo; id = info.AppUserModelId ?? ""; nom = info.DisplayInfo.DisplayName ?? ""; } catch (Exception) { } if (nom == "") nom = "Windows"; var tx = new List<string>();
            try { var b = n.Notification.Visual.Bindings.FirstOrDefault(); if (b != null) foreach (var t in b.GetTextElements()) { string s = (t.Text ?? "").Trim(); if (s != "") tx.Add(s); } } catch (Exception) { }
            return new Aviso { Id = n.Id, App = id != "" ? id : nom, Nombre = nom, Fecha = n.CreationTime.LocalDateTime, Titulo = tx.Count > 0 ? tx[0] : "Aviso sin texto", Texto = string.Join("\n", tx.Skip(1)), Icono = info != null && id != "" ? await Icono(id, info) : null };
        } catch (Exception) { return null; } }  // el aviso desaparecio mientras se leia
    async Task<ImageSource> Icono(string id, AppInfo info) {  // se pide una vez por programa; sin icono sale la inicial
        ImageSource i; if (iconos.TryGetValue(id, out i)) return i; iconos[id] = null;
        try { var t = Tarea(info.DisplayInfo.GetLogo(new Windows.Foundation.Size(64, 64)).OpenReadAsync()); if (await Task.WhenAny(t, Task.Delay(1500)) != t) return null;
            byte[] px; using (var f = await t) using (var d = new DataReader(f.GetInputStreamAt(0))) { await Tarea(d.LoadAsync((uint)f.Size)); px = new byte[d.UnconsumedBufferLength]; d.ReadBytes(px); } var m = new MemoryStream(px); return iconos[id] = Recorta(BitmapFrame.Create(m, BitmapCreateOptions.None, BitmapCacheOption.OnLoad)); } catch (Exception) { return null; } }
    static Task<R> Tarea<R>(Windows.Foundation.IAsyncOperation<R> o) {
        var t = new TaskCompletionSource<R>(); o.Completed = (x, e) => { if (e == IAsyncStatus.Completed) try { t.TrySetResult(x.GetResults()); } catch (Exception z) { t.TrySetException(z); } else t.TrySetException(x.ErrorCode ?? new OperationCanceledException()); }; return t.Task; }
    static ImageSource Recorta(BitmapSource b) {  // quita el margen transparente y deja solo una copia pequeña
        if (b.PixelWidth > 96) { double z = 96.0 / b.PixelWidth; b = new TransformedBitmap(b, new ScaleTransform(z, z)); } b = new FormatConvertedBitmap(b, PixelFormats.Bgra32, null, 0); int an = b.PixelWidth, al = b.PixelHeight, x0 = an, y0 = al, x1 = -1, y1 = -1; var px = new byte[an * al * 4]; b.CopyPixels(px, an * 4, 0);
        for (int y = 0; y < al; y++) for (int x = 0; x < an; x++) if (px[(y * an + x) * 4 + 3] > 20) { x0 = Math.Min(x0, x); x1 = Math.Max(x1, x); y0 = Math.Min(y0, y); y1 = Math.Max(y1, y); }
        var r = x1 < x0 ? new Int32Rect(0, 0, an, al) : new Int32Rect(x0, y0, x1 - x0 + 1, y1 - y0 + 1); var c = BitmapSource.Create(r.Width, r.Height, 96, 96, PixelFormats.Bgra32, null, px.Skip((r.Y * an + r.X) * 4).ToArray(), an * 4); c.Freeze(); return c; }

    void Quita(List<uint> ids) { if (oyente != null) foreach (var i in ids) try { oyente.RemoveNotification(i); } catch (Exception) { } avisos = avisos.Where(a => !ids.Contains(a.Id)).ToList(); firma = null; Vista(); }
    static void Abre(string id) {  // Windows no deja abrir el chat exacto desde aqui, solo el programa
        if (id.IndexOf('"') < 0) Process.Start("explorer.exe", "\"shell:AppsFolder\\" + id + "\""); }
    static string Hace(DateTime f) { double m = Math.Floor((DateTime.Now - f).TotalMinutes); var c = CultureInfo.InvariantCulture; return m < 1 ? "ahora" : m < 60 ? m + " min" : f.Date == DateTime.Today ? f.ToString("HH:mm", c) : f.Date == DateTime.Today.AddDays(-1) ? "ayer " + f.ToString("HH:mm", c) : f.ToString("dd/MM", c); }
    TextBlock Equis(List<uint> ids, string ayuda) { var e = T.Al(T.Ico(0xE8BB, 9, T.Suave), Dock.Right); e.Padding = new Thickness(8, 4, 0, 4); e.VerticalAlignment = VerticalAlignment.Top; e.ToolTip = ayuda; T.Clic(e, () => Quita(ids)); return e; }
    public override void Repinta() { Vista(); }
    void Vista() {
        int n = avisos.Count; ojo.Foreground = oculto ? T.Acento : T.Suave; ojo.ToolTip = oculto ? "Mostrar el texto de los avisos" : "Ocultar el texto de los avisos"; borrar.Visibility = n > 0 ? Visibility.Visible : Visibility.Collapsed; borrar.Text = DateTime.Now < confirma ? "¿Seguro? Toca otra vez" : "Borrar todas";
        detalle.Text = !permiso ? "Falta el permiso. Toca aquí para abrir Configuración" : n == 0 ? "Estás al día" : n == 1 ? "1 aviso" : n + " avisos"; detalle.Cursor = permiso ? null : Cursors.Hand; Resume(permiso ? n.ToString() : "Sin permiso", T.Acento); rollo.MaxHeight = Math.Max(200, Math.Min(620, App.AltoUtil - 140)) * App.Zoom; lista.Children.Clear();
        foreach (var g in avisos.OrderByDescending(a => a.Fecha).GroupBy(a => a.App)) {
            var l = g.ToList(); var a = l[0]; bool abierto = abiertos.Contains(g.Key); var p = new StackPanel(); var cab = new DockPanel(); cab.Children.Add(Equis(l.Select(x => x.Id).ToList(), "Borrar los de " + a.Nombre));
            if (a.Icono != null) { var i = new Image { Source = a.Icono, Width = 18, Height = 18, Margin = new Thickness(0, 0, 8, 0) }; RenderOptions.SetBitmapScalingMode(i, BitmapScalingMode.HighQuality); cab.Children.Add(i); }
            else cab.Children.Add(new Border { Width = 18, Height = 18, CornerRadius = new CornerRadius(9), Background = T.Acento, Margin = new Thickness(0, 0, 8, 0), Child = new TextBlock { Text = a.Nombre.Substring(0, 1).ToUpper(), FontSize = 11, FontWeight = FontWeights.Bold, Foreground = T.Oscuro, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } });
            var nom = T.Txt(l.Count > 1 ? a.Nombre + "  ·  " + l.Count : a.Nombre, 12, T.Suave); nom.VerticalAlignment = VerticalAlignment.Center; cab.Children.Add(nom); p.Children.Add(cab);
            foreach (var v in abierto ? l : l.Take(2)) {
                string app = v.App; var f = new DockPanel { Margin = new Thickness(0, 5, 0, 0), Background = Brushes.Transparent, ToolTip = "Abrir " + v.Nombre }; T.Clic(f, () => Abre(app)); f.Children.Add(Equis(new List<uint> { v.Id }, "Borrar este aviso")); var h = T.Al(T.Txt(Hace(v.Fecha), 11, T.Suave), Dock.Right); h.Margin = new Thickness(8, 2, 0, 0); f.Children.Add(h);
                var t = new StackPanel(); t.Children.Add(T.Txt(oculto ? "Aviso nuevo" : v.Titulo, 13, T.Texto, true)); if (v.Texto != "" && !oculto) { var x = T.Txt(v.Texto, 12, T.Suave); x.TextWrapping = TextWrapping.Wrap; x.MaxHeight = 34; t.Children.Add(x); } f.Children.Add(t); p.Children.Add(f); }
            if (l.Count > 2) { string k = g.Key; var m = T.Txt(abierto ? "Ver menos" : "Ver " + (l.Count - 2) + " más", 12, T.Acento); m.Margin = new Thickness(0, 6, 0, 0); T.Clic(m, () => { if (!abiertos.Remove(k)) abiertos.Add(k); Vista(); }); p.Children.Add(m); }
            lista.Children.Add(new Border { Background = T.Oscuro, CornerRadius = new CornerRadius(10), Padding = new Thickness(10, 7, 10, 8), Margin = new Thickness(0, 0, 0, 6), Child = p }); }
        if (V != null && Vivo && Mostrar != V.IsVisible) { if (Mostrar) V.Show(); else V.Hide(); App.Pide(); } }
    void Muestras() {
        uint k = 0; Action<string, string, string, int> m = (a, t, x, min) => avisos.Add(new Aviso { Id = ++k, App = a, Nombre = a, Titulo = t, Texto = x, Fecha = DateTime.Now.AddMinutes(-min) });
        m("WhatsApp", "Ana", "¿Nos vemos mañana a las 10 en la obra? Llevo los planos impresos y las muestras de porcelanato", 0); m("WhatsApp", "Grupo Obra", "Llegó el cemento", 12); m("WhatsApp", "Luis", "Listo", 40); m("WhatsApp", "Luis", "Te aviso", 45); m("Discord", "general", "Hay una versión nueva", 25); m("Claude", "Terminé", "El widget está listo para probar", 3); }
}
