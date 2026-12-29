// Cronometro y cuenta atras. Sigue contando aunque se cierre el programa: solo recuerda cuando empezo.
using System; using System.Globalization; using System.Windows; using System.Windows.Controls; using System.Windows.Media; using System.Windows.Threading;

class Cronometro : Modulo {
    bool atras, corre, aviso; double junto, total = 300; DateTime desde;  // junto: segundos acumulados antes de la ultima pausa
    Digitos dig; TextBlock rotulo; Border b1, b2, inicia; Grid minutos; readonly TextBlock[] luz = new TextBlock[3]; readonly DispatcherTimer rapido, fin; bool leido;
    public Cronometro() {
        Id = "cronometro"; Nombre = "Cronómetro"; Kanji = "活動限界";
        rapido = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(70) }; rapido.Tick += (s, e) => { if (App.Pausa || Contraido || !Vivo) rapido.Stop(); else App.Seguro(Id, Pinta); };
        fin = new DispatcherTimer(); fin.Tick += (s, e) => App.Seguro(Id, Pinta); }
    protected override UIElement Logo() { return T.Ico(0xE916, 16, T.Acento); }
    double Van { get { return junto + (corre ? Math.Max(0, (DateTime.UtcNow - desde).TotalSeconds) : 0); } }
    bool Agotado { get { return atras && Van >= total; } }
    static double Num(string k) { double v; return double.TryParse(App.A.Nota(k), NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? v : 0; }
    void Guarda() { if (App.Captura) return; var n = App.A.Notas; var c = CultureInfo.InvariantCulture; n["crono.atras"] = atras ? "si" : ""; n["crono.total"] = total.ToString(c); n["crono.junto"] = junto.ToString("0.###", c); n["crono.desde"] = corre ? desde.Ticks.ToString(c) : ""; n["crono.aviso"] = aviso ? "si" : ""; App.A.Guarda(); }
    void Lee() {
        if (leido) return; leido = true; atras = App.A.Nota("crono.atras") != ""; double t = Num("crono.total"); if (t >= 60 && t <= 35940) total = t; junto = Math.Max(0, Num("crono.junto")); aviso = App.A.Nota("crono.aviso") != "";
        long k; if (long.TryParse(App.A.Nota("crono.desde"), out k) && k > 0 && k <= DateTime.UtcNow.Ticks) { desde = new DateTime(k, DateTimeKind.Utc); corre = true; }
        if (App.Simular == "crono") { atras = corre = true; total = 300; desde = DateTime.UtcNow.AddSeconds(-14); } if (App.Simular == "limite") { atras = corre = true; total = 300; desde = DateTime.UtcNow.AddSeconds(-400); aviso = true; } }
    static Border Tecla(string t, Action a) { var b = T.Boton_(t, a); b.Padding = new Thickness(2, 5, 2, 6); return b; }
    static Grid Junta(params UIElement[] l) { var g = new Grid(); for (int i = 0; i < l.Length; i++) { g.ColumnDefinitions.Add(new ColumnDefinition()); if (i > 0) ((FrameworkElement)l[i]).Margin = new Thickness(5, 0, 0, 0); Grid.SetColumn(l[i], i); g.Children.Add(l[i]); } return g; }
    static void Marca(Border b, bool si) { b.Background = si ? T.Acento : T.Oscuro; ((TextBlock)b.Child).Foreground = si ? T.Oscuro : T.Suave; }
    Border Modo(string t, bool a) { return new Border { CornerRadius = T.R(8), Padding = new Thickness(4, 5, 4, 6), Child = new TextBlock { Text = t, FontSize = 12.5, HorizontalAlignment = HorizontalAlignment.Center } }.Con(b => T.Clic(b, () => { if (atras == a) return; atras = a; Cero(); })); }
    void Cero() { corre = aviso = false; junto = 0; Guarda(); Ajusta(); }
    void Total(double t) { total = Math.Max(60, Math.Min(35940, t)); Cero(); }
    void Anda() { if (Agotado) { Cero(); return; } if (corre) { junto = Van; corre = false; } else { desde = DateTime.UtcNow; corre = true; } Guarda(); Ajusta(); }
    protected override void Construir() {
        Lee(); Cuerpo.Children.Add(Junta(b1 = Modo("Cronómetro", false), b2 = Modo("Cuenta atrás", true)));
        rotulo = T.Txt("", 12, T.Suave); rotulo.Margin = new Thickness(0, 8, 0, 4); Cuerpo.Children.Add(rotulo);
        Cuerpo.Children.Add(dig = new Digitos { Height = 62 });
        var l = new Grid { Margin = new Thickness(0, 8, 0, 0) }; string[] n = { "Detenido", "En marcha", "Límite" };
        for (int i = 0; i < 3; i++) { l.ColumnDefinitions.Add(new ColumnDefinition()); luz[i] = T.Txt(T.May(n[i]), 11, T.Tenue, true); luz[i].HorizontalAlignment = HorizontalAlignment.Center; var b = new Border { BorderThickness = new Thickness(0, 0, 0, 3), Padding = new Thickness(0, 0, 0, 2), Margin = new Thickness(i == 0 ? 0 : 4, 0, 0, 0), Child = luz[i] }; Grid.SetColumn(b, i); l.Children.Add(b); }
        Cuerpo.Children.Add(l);
        var m = new UIElement[6]; int[] v = { 5, 15, 25, 45 }; m[0] = Tecla("−", () => Total(total - 60)); m[5] = Tecla("+", () => Total(total + 60)); ((Border)m[0]).ToolTip = "Un minuto menos"; ((Border)m[5]).ToolTip = "Un minuto más"; for (int i = 0; i < 4; i++) { int q = v[i]; m[i + 1] = Tecla(q.ToString(), () => Total(q * 60)); ((Border)m[i + 1]).ToolTip = q + " minutos"; }
        minutos = Junta(m); minutos.Margin = new Thickness(0, 8, 0, 0); Cuerpo.Children.Add(minutos);
        inicia = Tecla("Iniciar", Anda); var pie = Junta(inicia, Tecla("Reiniciar", Cero)); pie.Margin = new Thickness(0, 6, 0, 0); Cuerpo.Children.Add(pie); Ajusta(); }
    protected override FrameworkElement Tope { get { return dig; } }
    public override void Iniciar() { Ajusta(); }
    public override void Detener() { rapido.Stop(); fin.Stop(); }
    public override void Repinta() { Ajusta(); }
    public override void Tic() { if (corre) { Rapido(); Pinta(); } }
    void Rapido() { if (Vivo && corre && !Agotado && !Contraido && !App.Pausa) { if (!rapido.IsEnabled) rapido.Start(); } else rapido.Stop(); }
    void Ajusta() {
        Marca(b1, !atras); Marca(b2, atras); minutos.Visibility = atras && !corre && junto == 0 ? Visibility.Visible : Visibility.Collapsed; rotulo.Text = atras ? T.May("Tiempo restante") : T.May("Tiempo transcurrido");
        fin.Stop(); if (Vivo && atras && corre && !Agotado) { fin.Interval = TimeSpan.FromSeconds(Math.Min(86400, total - Van + 0.05)); fin.Start(); }  // avisa aunque haya un juego a pantalla completa
        Rapido(); Pinta(); }
    static string Texto(double s, bool corto) {
        long c = (long)Math.Floor(s * 100 + 1e-6); long h = c / 360000, m = c / 6000 % 60, g = c / 100 % 60; if (corto) return h > 0 ? h + ":" + m.ToString("00") + ":" + g.ToString("00") : m.ToString("00") + ":" + g.ToString("00");
        return h > 0 ? h + ":" + m.ToString("00") + "|:" + g.ToString("00") : m.ToString("00") + ":" + g.ToString("00") + "|:" + (c % 100).ToString("00"); }
    void Pinta() {
        bool ya = Agotado; double s = atras ? Math.Max(0, total - Van) : Van; bool cerca = atras && !ya && s <= Math.Min(60, total * 0.2) && (corre || junto > 0);
        if (ya && corre) { fin.Stop(); rapido.Stop(); corre = false; junto = total; if (!aviso) { aviso = true; App.Avisa("Se acabó el tiempo", "Terminó la cuenta de " + T.Tiempo(total)); } Guarda(); minutos.Visibility = Visibility.Collapsed; }
        var c = ya || cerca ? T.Rojo : T.Eva ? T.Rojo : T.Acento; dig.Pon(Texto(s, false), c); int k = ya || cerca ? 2 : corre ? 1 : 0;
        for (int i = 0; i < 3; i++) { bool si = i == k; var q = i == 2 ? T.Rojo : T.Acento; luz[i].Foreground = si ? q : T.Tenue; ((Border)luz[i].Parent).BorderBrush = si ? q : T.Carril; }
        ((TextBlock)inicia.Child).Text = ya ? "Listo" : corre ? "Pausar" : junto > 0 ? "Seguir" : "Iniciar";
        Resume(ya ? "Se acabó el tiempo" : Texto(s, true), ya || cerca ? T.Rojo : corre ? T.Acento : T.Suave); Emergencia(ya ? "Se acabó el tiempo" : null); }
}
static class Extra { public static E Con<E>(this E e, Action<E> a) { a(e); return e; } }
