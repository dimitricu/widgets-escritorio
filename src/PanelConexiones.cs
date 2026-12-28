// Ventana de Conexiones: lista, agregar, probar, cambiar y quitar.
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks; using System.Windows; using System.Windows.Controls; using System.Windows.Media;

class PanelConexiones : Ventanita {
    static readonly string[] Tipos = { "web", "servidor", "puerto" }; const string Uno = "\u0001";  // Uno: todavia sin nombre de widget
    Conexion c, vieja; string puerto = "", nuevo = "", aviso; Brush color; bool quitar; int turno;
    public PanelConexiones() : base("Conexiones", 380) { Refresca(); }
    public override void Refresca() { if (c == null) Lista(); else Ficha(); }
    protected override void Escape() { if (c == null) Close(); else Vuelve(); }
    void Vuelve() { c = vieja = null; aviso = null; quitar = false; turno++; Refresca(); }
    public void Edita(Conexion v) {
        vieja = v; aviso = null; quitar = false; turno++; nuevo = ""; c = v != null ? v.Copia() : new Conexion { Widget = Conexion.Fijo ?? Uno }; puerto = c.Puerto > 0 ? c.Puerto.ToString() : ""; Refresca(); }

    void Lista() {
        Limpia("Conexiones", null); var s = new StackPanel();
        foreach (var g in Conexion.Lista.GroupBy(q => q.Widget)) {
            var t = T.Txt(g.Key, 12, T.Suave); t.Margin = new Thickness(2, 10, 0, 6); s.Children.Add(t); var caja = new StackPanel(); s.Children.Add(new Border { Background = T.Oscuro, CornerRadius = new CornerRadius(10), Padding = new Thickness(12, 5, 12, 5), Child = caja });
            foreach (var q in g) {
                var x = q; var f = new DockPanel { Margin = new Thickness(0, 5, 0, 5), Background = Brushes.Transparent, ToolTip = "Cambiar o quitar" }; var i = x.Dibujo(16, T.Suave); i.Margin = new Thickness(0, 0, 10, 0); i.VerticalAlignment = VerticalAlignment.Center; f.Children.Add(i); f.Children.Add(T.Al(T.Ico(0xE70F, 12, T.Tenue), Dock.Right));
                var l = new StackPanel { Margin = new Thickness(0, 0, 8, 0) }; l.Children.Add(T.Txt(x.Grupo != "" ? x.Grupo + ": " + x.Nombre : x.Nombre, 13, T.Texto)); l.Children.Add(T.Txt(x.Detalle, 11.5, T.Suave)); f.Children.Add(l); T.Clic(f, () => Edita(x)); caja.Children.Add(f); } }
        if (Conexion.Lista.Count == 0) { var v = T.Txt("Todavía no hay conexiones", 13, T.Suave); v.Margin = new Thickness(2, 10, 0, 4); s.Children.Add(v); }
        todo.Children.Add(new ScrollViewer { MaxHeight = Math.Max(300, SystemParameters.WorkArea.Height - 180), VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = s }); var b = T.Boton_("Agregar conexión", () => Edita(null)); b.Margin = new Thickness(0, 12, 0, 0); todo.Children.Add(b); }

    TextBox Campo(string t, string v, Action<string> pon, string ayuda = null) {
        Titulo(t); var x = new TextBox { Text = v, FontSize = 13, Background = Brushes.Transparent, BorderThickness = new Thickness(0), Foreground = T.Texto, CaretBrush = T.Texto, SelectionBrush = T.Acento, MaxLength = 400 };
        x.TextChanged += (s, e) => { pon(x.Text); turno++; Avisa(null, null); };
        todo.Children.Add(new Border { Background = T.Oscuro, CornerRadius = new CornerRadius(8), Padding = new Thickness(8, 6, 8, 7), Margin = new Thickness(0, 5, 0, 0), Child = x }); if (ayuda != null) x.ToolTip = ayuda; return x; }
    TextBlock letrero;
    void Avisa(string t, Brush b) { aviso = t; color = b; if (letrero == null) return; letrero.Text = t ?? ""; letrero.Foreground = b ?? T.Suave; letrero.Visibility = t == null ? Visibility.Collapsed : Visibility.Visible; }
    Border Ficha_(UIElement e, bool si, Action a) { var b = new Border { Background = si ? T.Acento : T.Oscuro, CornerRadius = new CornerRadius(8), Padding = new Thickness(10, 6, 10, 7), Margin = new Thickness(0, 0, 6, 6), Child = e }; T.Clic(b, () => { a(); turno++; aviso = null; Refresca(); }); return b; }
    TextBlock Letra(string t, bool si) { return T.Txt(t, 12.5, si ? T.Oscuro : T.Suave); }

    void Ficha() {
        Limpia(vieja == null ? "Nueva conexión" : "Cambiar conexión", Vuelve); letrero = null; bool web = c.Tipo == "web", serv = c.Tipo == "servidor";
        Elige(new[] { "Página web", "Servidor Linux", "Equipo de red" }, Array.IndexOf(Tipos, c.Tipo), k => { if (c.Tipo == Tipos[k]) return; c.Tipo = Tipos[k]; c.Icono = ""; c.Exacto = c.Vps = false; c.Contenedor = ""; turno++; aviso = null; if (c.Tipo == "servidor" && c.Widget == Conexion.Fijo) c.Widget = Uno; });
        var primero = Campo("Nombre", c.Nombre, t => { c.Nombre = t; c.Quien = ""; c.Plural = false; }); Campo(web ? "Dirección que se revisa" : "IP o dirección", c.Dir, t => c.Dir = t, web ? "Por ejemplo: midominio.com" : "Por ejemplo: 192.168.1.50");
        if (!web) Campo(serv ? "Puerto SSH (22 si lo dejas vacío)" : "Puerto", puerto, t => puerto = t, serv ? null : "Por ejemplo: 22, 80, 443 u 8096 para Jellyfin");
        if (serv) {
            Campo("Usuario", c.Usuario, t => c.Usuario = t); var l = Campo("Archivo de la llave SSH", c.Llave, t => c.Llave = t, "Solo se guarda la ruta, no la llave");
            var b = T.Boton_("Buscar llave", () => { var d = new Microsoft.Win32.OpenFileDialog { Title = "Elige la llave SSH (la que no termina en .pub)", Filter = "Todos los archivos|*.*", InitialDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), ".ssh") }; if (d.ShowDialog(this) == true) l.Text = d.FileName; }); b.Margin = new Thickness(0, 6, 0, 0); todo.Children.Add(b); }
        else { Campo("Al hacer clic abre (opcional)", c.Abre, t => c.Abre = t, web ? "Vacío: abre la misma dirección" : "Por ejemplo: http://192.168.1.50:8096"); Campo("Grupo (opcional)", c.Grupo, t => { c.Grupo = t; c.Quien = ""; c.Plural = false; }, "Las que tienen el mismo grupo salen juntas en una línea"); }
        Titulo("Widget"); var w = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) }; var hay = Conexion.Propios(); if (!serv && Conexion.Fijo != null) hay.Insert(0, Conexion.Fijo);
        foreach (var n in hay) { string q = n; bool si = c.Widget == q; w.Children.Add(Ficha_(Letra(q, si), si, () => c.Widget = q)); } bool otro = !hay.Contains(c.Widget); w.Children.Add(Ficha_(Letra("Nuevo", otro), otro, () => c.Widget = Uno)); todo.Children.Add(w);
        if (otro) Campo("Nombre del widget nuevo", nuevo, t => nuevo = t, "Vacío: usa el nombre de la conexión");
        if (c.Widget != Conexion.Fijo) {
            Titulo("Icono"); var g = new WrapPanel { Margin = new Thickness(0, 6, 0, 0) }; string actual = c.Icono != "" ? c.Icono : web ? "E774" : serv ? "E977" : "E968";
            foreach (var n in Conexion.Iconos) { string q = n; bool si = q == actual; g.Children.Add(Ficha_(T.Ico(Convert.ToInt32(q, 16), 14, si ? T.Oscuro : T.Suave), si, () => c.Icono = q)); }
            bool img = !Conexion.Iconos.Contains(actual); g.Children.Add(Ficha_(img ? (UIElement)c.Dibujo(16, T.Oscuro) : Letra("Imagen", false), img, EligeImagen)); todo.Children.Add(g); }
        letrero = T.Txt("", 12.5, T.Suave); letrero.TextWrapping = TextWrapping.Wrap; letrero.Margin = new Thickness(2, 10, 0, 0); todo.Children.Add(letrero); Avisa(aviso, color);
        var p = new System.Windows.Controls.Primitives.UniformGrid { Rows = 1, Margin = new Thickness(-3, 12, -3, 0) }; Action<string, Action> bot = (t, a) => { var b = T.Boton_(t, a); b.Margin = new Thickness(3, 0, 3, 0); p.Children.Add(b); };
        if (vieja != null) bot(quitar ? "Sí, quitar" : "Quitar", Quita); bot("Probar", Prueba); bot("Guardar", Guarda); todo.Children.Add(p); if (vieja == null && c.Nombre == "") primero.Loaded += (s, e) => primero.Focus(); }

    void EligeImagen() {
        var d = new Microsoft.Win32.OpenFileDialog { Title = "Elige una imagen", Filter = "Imágenes|*.png;*.jpg;*.jpeg;*.bmp;*.ico" }; if (d.ShowDialog(this) == true) PonImagen(d.FileName); }
    public void PonImagen(string f) {  // se copia, asi no se pierde si mueven la original
        string n = "cx-" + DateTime.Now.ToString("yyyyMMddHHmmss") + Path.GetExtension(f).ToLowerInvariant(); Directory.CreateDirectory(Conexion.Logos); File.Copy(f, Path.Combine(Conexion.Logos, n), true); c.Icono = n; }
    Conexion Lista_(out string mal) {
        var q = c.Copia(); if (!Lista0(q.Widget)) q.Widget = nuevo.Trim(); int n = 0; if (q.Tipo == "web") puerto = ""; if (puerto.Trim() != "" && !int.TryParse(puerto.Trim(), out n)) { mal = "El puerto debe ser un número"; return null; }
        q.Puerto = n; if (q.Tipo != "servidor") q.Usuario = q.Llave = ""; else q.Grupo = q.Abre = ""; if (q.Tipo == "puerto" && n == 0) { mal = "Falta el puerto"; return null; }
        if (vieja != null && q.Dir.Trim() != vieja.Dir) { q.Exacto = q.Vps = false; q.Contenedor = ""; }  // otra direccion ya no es la de fabrica
        mal = q.Arregla(); if (mal == null && q.Tipo == "servidor" && !File.Exists(q.Llave)) mal = "No encuentro el archivo de la llave"; return mal == null ? q : null; }
    bool Lista0(string w) { return w != Uno && (w == Conexion.Fijo || Conexion.Propios().Contains(w)); }
    public async void Prueba() {
        string mal; var q = Lista_(out mal); if (q == null) { Avisa(mal, T.Rojo); return; } int este = ++turno; Avisa("Probando…", T.Suave); string t = null; bool si = false;
        try { await Task.Factory.StartNew(() => si = q.Prueba(out t), TaskCreationOptions.LongRunning); } catch (Exception e) { App.Anota("probar", e); t = "No se pudo hacer la prueba"; si = false; }
        if (este == turno) Avisa(t, si ? T.Verde : T.Rojo); }  // si cambiaste algo mientras tanto, ese resultado ya no vale
    public void Guarda() {
        string mal; var q = Lista_(out mal); if (q == null) { Avisa(mal, T.Rojo); return; } var l = Conexion.Lista.ToList(); int i = vieja == null ? -1 : l.IndexOf(vieja); if (i < 0) l.Add(q); else l[i] = q; Pon(l); }
    public void Quita() { if (!quitar) { quitar = true; aviso = "Se deja de vigilar; no se borra nada del servidor"; color = T.Suave; Refresca(); return; } Pon(Conexion.Lista.Where(q => q != vieja).ToList()); }
    void Pon(List<Conexion> l) { if (App.PonConexiones(l)) Vuelve(); else Avisa("No se pudo guardar el archivo de conexiones", T.Rojo); }
}
