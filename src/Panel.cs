// Panel de control: activar, ordenar y anclar los widgets.
using System; using System.Collections.Generic; using System.Linq; using System.Windows; using System.Windows.Controls; using System.Windows.Input; using System.Windows.Media;

abstract class Ventanita : Window {  // lo comun de las ventanas del panel
    protected readonly StackPanel todo = new StackPanel(); readonly Border marco;
    protected Ventanita(string titulo, double ancho) {
        Title = titulo; Width = ancho; SizeToContent = SizeToContent.Height; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false;
        FontFamily = T.Letra; Foreground = T.Texto; UseLayoutRounding = true; WindowStartupLocation = WindowStartupLocation.Manual; TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
        var r = App.Cerca(ancho, 500); Left = r.X; Top = r.Y;
        Content = marco = new Border { CornerRadius = T.R(16), BorderThickness = new Thickness(1), Padding = new Thickness(16, 12, 16, 16), Child = capas }; capas.Children.Add(todo);
        MouseLeftButtonDown += (s, e) => { try { DragMove(); } catch (InvalidOperationException) { } }; KeyDown += (s, e) => { if (e.Key == Key.Escape) Escape(); }; }
    readonly Grid capas = new Grid();
    public abstract void Refresca();
    protected virtual void Escape() { Close(); }
    protected void Limpia(string titulo, Action atras) {
        if (capas.Children.Count > 1) capas.Children.RemoveAt(1); if (T.Mod) capas.Children.Add(Grano.Capa(new Thickness(-16, -12, -16, -16)));
        todo.Children.Clear(); FontFamily = T.Letra; FontStretch = T.Estira; marco.CornerRadius = T.R(16); marco.Background = T.Fondo; marco.BorderBrush = T.Acento; Foreground = T.Texto;
        var cab = new DockPanel { Background = Brushes.Transparent }; var x = T.Al(T.Ico(0xE8BB, 10, T.Suave), Dock.Right); x.Padding = new Thickness(10, 8, 0, 8); x.ToolTip = "Cerrar"; T.Clic(x, Close); cab.Children.Add(x);
        if (atras != null) { var v = T.Ico(0xE72B, 13, T.Suave); v.Padding = new Thickness(0, 6, 10, 6); v.ToolTip = "Volver"; T.Clic(v, atras); cab.Children.Add(v); }
        cab.Children.Add(T.Txt(T.May(titulo), 17, T.Cabeza, true)); todo.Children.Add(cab); }
    protected void Titulo(string t) { var b = T.Txt(t, 12, T.Suave); b.Margin = new Thickness(2, 12, 0, 0); todo.Children.Add(b); }
    protected StackPanel Caja() { var s = new StackPanel(); todo.Children.Add(new Border { Background = T.Oscuro, CornerRadius = T.R(10), Padding = new Thickness(12, 5, 12, 5), Margin = new Thickness(0, 8, 0, 0), Child = s }); return s; }
    protected void Opcion(StackPanel s, string t, bool si, Action a) { var f = new DockPanel { Margin = new Thickness(0, 4, 0, 4) }; var i = T.Al(new Interruptor(40, 22), Dock.Right); i.Pon(si, null); T.Clic(i, () => { a(); App.Ajusta(); Refresca(); }); f.Children.Add(i); var n = T.Txt(t, 13, T.Texto); n.VerticalAlignment = VerticalAlignment.Center; f.Children.Add(n); s.Children.Add(f); }
    protected void Colores(string[][] l, string cual, Action<string> a) {
        var s = new System.Windows.Controls.Primitives.UniformGrid { Rows = 1, Margin = new Thickness(0, 6, 0, 0) };
        foreach (var c in l) { string h = c[1]; bool si = h == cual; var b = new Border { Width = 30, Height = 30, CornerRadius = T.R(15), BorderThickness = new Thickness(2), BorderBrush = si ? T.Texto : Brushes.Transparent, Background = Brushes.Transparent, ToolTip = c[0], Child = new Border { Margin = new Thickness(2), CornerRadius = T.R(11), Background = T.B(h), BorderBrush = T.Apagado, BorderThickness = new Thickness(1) } }; T.Clic(b, () => { a(h); Refresca(); }); s.Children.Add(b); }
        todo.Children.Add(s); }
    protected void Elige(string[] op, int cual, Action<int> a) {
        var g = new Grid { Margin = new Thickness(0, 6, 0, 0) };
        for (int k = 0; k < op.Length; k++) { int q = k; bool si = k == cual; g.ColumnDefinitions.Add(new ColumnDefinition()); var b = new Border { Background = si ? T.Acento : T.Oscuro, CornerRadius = T.R(8), Margin = new Thickness(k == 0 ? 0 : 3, 0, k == op.Length - 1 ? 0 : 3, 0), Padding = new Thickness(4, 6, 4, 7), Child = new TextBlock { Text = op[k], FontSize = 12.5, Foreground = si ? T.Oscuro : T.Suave, HorizontalAlignment = HorizontalAlignment.Center } };
            Grid.SetColumn(b, k); T.Clic(b, () => { a(q); App.Ajusta(); Refresca(); }); g.Children.Add(b); }
        todo.Children.Add(g); }
}

class Panel_ : Ventanita {
    public Panel_() : base("Widgets", 340) { Refresca(); }
    public override void Refresca() {
        var A = App.A; Limpia("Widgets", null);
        var caja = Caja();
        foreach (var id in A.Columnas.SelectMany(c => c).ToList()) {
            var m = App.Mods.Find(q => q.Id == id); if (m == null) continue; var f = new DockPanel { Margin = new Thickness(0, 4, 0, 4) }; var i = T.Al(new Interruptor(40, 22), Dock.Right); i.Pon(m.Vivo, null); T.Clic(i, () => { App.Cambia(m); Refresca(); }); f.Children.Add(i);
            foreach (int d in new[] { 1, -1 }) { int dd = d; var b = T.Al(T.Ico(d > 0 ? 0xE70D : 0xE70E, 11, A.Libre ? T.Apagado : T.Suave), Dock.Right); b.Padding = new Thickness(6, 5, d > 0 ? 14 : 6, 5); b.ToolTip = d > 0 ? "Bajar" : "Subir"; if (!A.Libre) T.Clic(b, () => { App.Sube(m, dd); Refresca(); }); f.Children.Add(b); }
            var n = T.Txt(m.Nombre, 13.5, m.Vivo ? T.Texto : T.Tenue); n.VerticalAlignment = VerticalAlignment.Center; f.Children.Add(n); caja.Children.Add(f); }
        var cx = T.Boton_("Conexiones", App.AbreConexiones); cx.ToolTip = "Agregar o cambiar páginas, servidores y equipos"; cx.Margin = new Thickness(0, 8, 0, 0); todo.Children.Add(cx);
        Titulo("Tamaño"); int[] tam = { 100, 115, 130 }; Elige(new[] { "Pequeño", "Mediano", "Grande" }, Array.IndexOf(tam, A.Tamano), k => App.PonTamano(tam[k]));
        Titulo("Tema"); Elige(new[] { "Clásico", "Evangelion", "Moderno" }, A.Tema, k => App.PonTema(k));
        if (!A.Eva) { Titulo("Color de fondo"); Colores(T.Fondos, A.Fondo, h => App.PonColores(h, A.Acento)); Titulo("Color de detalle"); Colores(T.Acentos, A.Acento, h => App.PonColores(A.Fondo, h)); }
        Titulo("Anclaje");
        Elige(new[] { "En columnas", "Libre" }, A.Libre ? 1 : 0, k => A.Libre = k == 1);
        if (!A.Libre) { Elige(new[] { "Izquierda", "Derecha" }, A.Derecha ? 1 : 0, k => A.Derecha = k == 1); Elige(new[] { "Arriba", "Abajo" }, A.Arriba ? 0 : 1, k => A.Arriba = k == 0); }
        int n2 = App.Cuantas; if (n2 > 1) Elige(Enumerable.Range(1, n2).Select(k => "Pantalla " + k).ToArray(), A.Pantalla < n2 ? A.Pantalla : 0, k => { A.Pantalla = k; if (A.Libre) A.Puntos.Clear(); });
        var o = Caja(); Opcion(o, "Bloquear posiciones", A.Fijo, () => A.Fijo = !A.Fijo); Opcion(o, "Organizar archivos del escritorio", A.Organizar, () => A.Organizar = !A.Organizar);
        if (Actualizar.Activo) {
            var v = new DockPanel { Margin = new Thickness(0, 4, 0, 4) }; bool hay = Actualizar.Nueva != null; if (!Actualizar.Ocupado) { var b = T.Al(T.Txt(hay ? "Actualizar" : "Buscar", 13, T.Acento, true), Dock.Right); b.Padding = new Thickness(10, 2, 0, 2); b.VerticalAlignment = VerticalAlignment.Center; T.Clic(b, () => { if (hay) Actualizar.Instala(); else Actualizar.Busca(true); }); v.Children.Add(b); }
            var l = new StackPanel(); l.Children.Add(T.Txt(hay ? "Hay una versión nueva: " + Actualizar.Nueva : "Versión " + Edicion.Version, 13, T.Texto)); if (Actualizar.Estado != "") { var e = T.Txt(Actualizar.Estado, 12, Actualizar.Mal ? T.Rojo : T.Suave); e.TextWrapping = TextWrapping.Wrap; l.Children.Add(e); } v.Children.Add(l); Caja().Children.Add(v); }
        var g = new Grid { Margin = new Thickness(0, 12, 0, 0) }; g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) }); g.ColumnDefinitions.Add(new ColumnDefinition());
        var b1 = T.Boton_("Restablecer orden", () => { App.Restablece(); Refresca(); }); var b2 = T.Boton_("Salir", App.Sal); b2.ToolTip = "Cierra todos los widgets"; Grid.SetColumn(b2, 2); g.Children.Add(b1); g.Children.Add(b2); todo.Children.Add(g); }
}
