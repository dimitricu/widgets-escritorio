// Conexiones que se agregan desde el panel: paginas web, servidores Linux y equipos o puertos de la red.
using System; using System.Collections.Generic; using System.Diagnostics; using System.Globalization; using System.IO; using System.Linq; using System.Net.Sockets; using System.Text; using System.Text.RegularExpressions; using System.Threading; using System.Threading.Tasks;
using System.Windows; using System.Windows.Controls; using System.Windows.Media;

class Conexion {
    public static readonly string Fijo = Edicion.Fijo;  // un widget hecho a la medida que tambien acepta paginas y equipos; null si no hay
    public string Tipo = "web", Nombre = "", Grupo = "", Widget = "", Dir = "", Abre = "", Usuario = "", Llave = "", Icono = "", Contenedor = "", Quien = ""; public int Puerto; public bool Plural, Exacto, Vps;
    public static List<Conexion> Lista = new List<Conexion>(); static string ruta;
    public Conexion Copia() { return (Conexion)MemberwiseClone(); }
    public string Host { get { Uri u; return Tipo != "web" ? Dir : Uri.TryCreate(Dir, UriKind.Absolute, out u) ? u.Host : ""; } }
    public bool Publica { get { return !Privada(Host); } }
    public string Detalle { get { return Tipo == "web" ? Regex.Replace(Dir, "^https?://|/$", "") : Tipo == "puerto" ? Dir + ", puerto " + Puerto : Usuario + "@" + Dir; } }
    public static bool Privada(string h) { h = h.Trim('[', ']').ToLowerInvariant(); if (h.IndexOf(':') >= 0) return Regex.IsMatch(h, "^(::1$|fe80:|f[cd])"); return h.IndexOf('.') < 0 || Regex.IsMatch(h, @"\.(local|lan|home|internal|localhost)$") || Regex.IsMatch(h, @"^(10|127|192\.168|169\.254|172\.(1[6-9]|2\d|3[01])|100\.(6[4-9]|[7-9]\d|1[01]\d|12[0-7]))\.[\d.]+$"); }

    public static void Carga(string r) {
        ruta = r; Lista = new List<Conexion>();
        try {
            foreach (var j in J.Lee(File.ReadAllText(r))["conexiones"].L) {
                var c = new Conexion { Tipo = j["tipo"].S, Nombre = j["nombre"].S, Grupo = j["grupo"].S, Widget = j["widget"].S, Dir = j["direccion"].S, Abre = j["abre"].S, Usuario = j["usuario"].S, Llave = j["llave"].S, Icono = j["icono"].S, Contenedor = j["contenedor"].S, Quien = j["quien"].S, Puerto = (int)j["puerto"].N, Plural = j["plural"].Si, Exacto = j["exacto"].Si, Vps = j["vps"].Si };
                string mal = c.Arregla(); if (mal == null) Lista.Add(c); else App.Anota("conexiones", new FormatException(c.Nombre + ": " + mal)); }
        } catch (FileNotFoundException) { Lista = Edicion.Fabrica(); Guarda(); }
        catch (Exception e) { App.Anota("conexiones", e); try { File.Copy(r, r + ".danado", true); } catch { } Lista = Edicion.Fabrica(); } }
    public object Dato() {
        var d = new Dictionary<string, object> { { "tipo", Tipo }, { "nombre", Nombre }, { "widget", Widget }, { "direccion", Dir } }; Action<string, string> si = (k, v) => { if (v != "") d[k] = v; };
        si("grupo", Grupo); si("abre", Abre); si("usuario", Usuario); si("llave", Llave); si("icono", Icono); si("contenedor", Contenedor); si("quien", Quien); if (Puerto > 0) d["puerto"] = Puerto; if (Plural) d["plural"] = true; if (Exacto) d["exacto"] = true; if (Vps) d["vps"] = true; return d; }
    public static bool Guarda() {
        try { File.WriteAllText(ruta + ".nuevo", J.Escribe(new Dictionary<string, object> { { "conexiones", Lista.Select(c => c.Dato()).ToList() } })); if (File.Exists(ruta)) File.Replace(ruta + ".nuevo", ruta, null); else File.Move(ruta + ".nuevo", ruta); return true; } catch (Exception e) { App.Anota("guardar conexiones", e); return false; } }
    public static string Firma(string widget) { return string.Join("\n", Lista.Where(c => c.Widget == widget).Select(c => J.Escribe(c.Dato()))); }
    public static List<string> Propios() { return Lista.Select(c => c.Widget).Where(w => w != Fijo).Distinct().ToList(); }

    static bool Url(ref string u) {
        u = u.Trim(); if (u == "") return false; if (u.IndexOf("://") < 0) u = (Privada(Regex.Replace(u, "[:/].*$", "")) ? "http://" : "https://") + u;
        Uri r; return Uri.TryCreate(u, UriKind.Absolute, out r) && (r.Scheme == "http" || r.Scheme == "https") && r.Host != "" && r.UserInfo == ""; }
    public string Arregla() {  // limpia lo escrito y dice que falta; null si esta bien. Lo que va al comando ssh solo acepta letras seguras
        Nombre = Nombre.Trim(); Grupo = Grupo.Trim(); Widget = Widget.Trim(); Dir = Dir.Trim(); Abre = Abre.Trim(); Usuario = Usuario.Trim(); Llave = Llave.Trim().Trim('"');
        if (Tipo != "web" && Tipo != "servidor" && Tipo != "puerto") return "Tipo desconocido"; if (Nombre == "") return "Falta el nombre"; if (Widget == "") Widget = Nombre;
        if (Tipo == "web") { if (Dir == "") return "Falta la dirección"; if (!Url(ref Dir)) return "La dirección no es válida. Escríbela sin usuario ni contraseña"; }
        else {
            if (Dir == "") return "Falta la dirección o IP"; if (!Regex.IsMatch(Dir, @"^[A-Za-z0-9][A-Za-z0-9._:-]*$")) return "Escribe solo la IP o el nombre del equipo";
            if (Tipo == "servidor" && Puerto == 0) Puerto = 22; if (Puerto < 1 || Puerto > 65535) return "El puerto va de 1 a 65535"; }
        if (Tipo == "servidor") {
            Abre = ""; if (Widget == Fijo) return "Un servidor Linux va en su propio widget"; if (!Regex.IsMatch(Usuario, @"^[A-Za-z0-9_][A-Za-z0-9._-]*$")) return Usuario == "" ? "Falta el usuario" : "El usuario tiene caracteres no válidos";
            if (Llave == "") return "Falta el archivo de la llave SSH"; if (Llave.EndsWith(".pub", StringComparison.OrdinalIgnoreCase)) return "Esa es la llave pública. Elige la que no termina en .pub"; if (Llave.IndexOfAny(Path.GetInvalidPathChars()) >= 0) return "La ruta de la llave no es válida"; }
        else if (Abre != "" && !Url(ref Abre)) return "La dirección que se abre al hacer clic no es válida";
        return null; }

    // ---- Revisar ----
    public bool Bien(int cod) { return Exacto ? cod == 200 : cod >= 200 && cod < 400 || cod == 401 || cod == 403; }  // 401 y 403: el servicio vive, pero pide permiso
    public int Codigo(out int ms) {  // 0: no hubo respuesta
        if (Tipo == "web") return Web.Codigo(Dir, out ms, !Publica);
        var t = Stopwatch.StartNew(); bool si = false;
        try { using (var c = new TcpClient()) { var a = c.BeginConnect(Dir, Puerto, null, null); if (a.AsyncWaitHandle.WaitOne(5000)) { c.EndConnect(a); si = true; } } } catch (SocketException) { } catch (ArgumentException) { }
        ms = (int)t.ElapsedMilliseconds; return si ? 200 : 0; }
    public LecturaSsh Lectura(Action<string> linea) { return new LecturaSsh(Llave, Usuario + "@" + Dir, "python3 -I -u -", Opciones, Guion, 30, linea, true); }
    // accept-new: guarda la identidad del servidor la primera vez y se niega si despues cambia
    string Opciones { get { return "-p " + Puerto + " -o StrictHostKeyChecking=accept-new -o ConnectTimeout=10 -o ServerAliveInterval=10 -o ServerAliveCountMax=2"; } }
    static string Guion { get { return Path.Combine(App.Dir, "guiones", "estado-linux.py"); } }
    public bool Prueba(out string t) {  // la llama el boton Probar, en segundo plano
        if (Tipo != "servidor") {
            int ms, c = Codigo(out ms); bool si = Bien(c); t = si ? (c == 401 || c == 403 ? "Responde, aunque pide permiso para entrar" : "Responde bien, en " + ms + " ms") : c > 0 ? "Contestó con el error " + c : Tipo == "web" ? "No hubo respuesta o su certificado no es válido" : "Ese equipo no responde en el puerto " + Puerto; return si; }
        if (!File.Exists(Llave)) { t = "No encuentro el archivo de la llave"; return false; }
        var i = new ProcessStartInfo("ssh.exe", LecturaSsh.Args(Llave, Usuario + "@" + Dir, "python3 -I -u -", Opciones)) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8 };
        using (var p = Process.Start(i)) {
            var err = new StringBuilder(); p.ErrorDataReceived += (s, e) => { lock (err) if (e.Data != null) err.AppendLine(e.Data); }; p.BeginErrorReadLine(); bool tarde = false; string l = null;
            using (new Timer(s => { tarde = true; try { p.Kill(); } catch { } }, null, 30000, Timeout.Infinite)) {
                try { var b = File.ReadAllBytes(Guion); p.StandardInput.BaseStream.Write(b, 0, b.Length); p.StandardInput.Close(); } catch (IOException) { }
                l = p.StandardOutput.ReadLine(); if (l == null) p.WaitForExit(3000); }
            try { if (!p.HasExited) p.Kill(); } catch { }
            if (l != null) try { var d = J.Lee(l); if (!d["mem"].Nulo) { t = "Conectado. CPU " + d["cpu"].S + " %, RAM " + d["mem"].S + " %, disco " + d["disco"].S + " %" + (d["cont"].Nulo ? "" : ", " + d["cont"].Claves.Count() + " contenedores"); return true; } } catch (FormatException) { }
            string x; lock (err) x = err.ToString(); Func<string, bool> hay = q => x.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;
            t = tarde ? "Tardó demasiado en contestar" : hay("IDENTIFICATION HAS CHANGED") ? "La identidad del servidor cambió. Si no lo reinstalaste, no te conectes" : hay("Permission denied") ? "El servidor no aceptó ese usuario con esa llave" : hay("UNPROTECTED") || hay("invalid format") || hay("error in libcrypto") ? "Windows no pudo usar ese archivo de llave"
                : hay("resolve hostname") ? "No encuentro esa dirección" : hay("refused") ? "El equipo contesta, pero no acepta SSH en el puerto " + Puerto : hay("timed out") || hay("unreachable") ? "El servidor no contesta" : hay("python3") ? "Entra bien, pero el servidor no tiene Python 3" : "Entró, pero no pude leer su estado. ¿Es un servidor Linux?";
            if (t.StartsWith("Entró") && x.Trim() != "") t = "No se pudo conectar: " + x.Trim().Split('\n').Last().Trim(); return false; } }

    // ---- Iconos: un codigo de la letra de Windows o el nombre de una imagen de la carpeta logos ----
    public static readonly string[] Iconos = { "E774", "E977", "E968", "E753", "E714", "E80F", "E8B7", "E7FC" };
    public static string Logos { get { return Path.Combine(App.Datos, "logos"); } }
    public FrameworkElement Dibujo(double alto, Brush c) {
        string i = Icono == "" ? Tipo == "web" ? "E774" : Tipo == "servidor" ? "E977" : "E968" : Icono; int n;
        if (i.Length == 4 && int.TryParse(i, NumberStyles.HexNumber, CultureInfo.InvariantCulture, out n)) return T.Ico(n, alto * 0.86, c);
        var m = T.Imagen(Path.Combine(Logos, Path.GetFileName(i)), alto); return m != null ? (FrameworkElement)m : T.Ico(0xE774, alto * 0.86, c); }
}

class Parte { public string N, Txt = "Revisando", Ayuda; public Brush Color = T.Suave; public void Pon(string t, Brush c, string a) { Txt = t; Color = c; Ayuda = a; } }
class Sitio : Parte {
    public Conexion X; public int Fallos, Codigo, Ms; public bool? Ok;
    public Sitio(Conexion c) { X = c; N = c.Nombre; }
    public string G { get { return X.Grupo != "" ? X.Grupo : X.Nombre; } }
    public string Abre { get { return X.Abre != "" ? X.Abre : X.Tipo == "web" ? X.Dir : null; } }
    public string Quien { get { return X.Quien != "" ? X.Quien : X.Grupo != "" ? X.Nombre + " de " + X.Grupo : X.Nombre; } }
    public string Falla { get { return X.Tipo == "web" ? X.Plural ? " no abren" : " no abre" : " no responde"; } }
    public void Estado(bool sinRed) {
        if (sinRed && X.Publica) Pon("Sin dato", T.Suave, null);
        else if (Ok == false) Pon(X.Tipo == "web" ? "No abre" : "No responde", T.Rojo, Codigo > 0 ? "El servidor contestó con el error " + Codigo : X.Tipo == "web" ? "No hubo respuesta o el certificado no es válido" : "No acepta conexiones en el puerto " + X.Puerto);
        else if (Fallos > 0) Pon("Comprobando", T.Ambar, "No contestó una vez; se vuelve a probar"); else if (Ok == true) Pon("Funciona", T.Verde, "Contestó en " + Ms + " ms"); else Pon("Revisando", T.Suave, null); }
}
class Fila {  // una linea del widget: las conexiones con el mismo grupo van juntas
    public string N; public TextBlock V; public List<Parte> P = new List<Parte>();
    public static List<Fila> Junta(IEnumerable<Sitio> l) { var r = new List<Fila>(); foreach (var s in l) { var f = r.Find(q => q.N == s.G); if (f == null) r.Add(f = new Fila { N = s.G }); f.P.Add(s); } return r; }
    public FrameworkElement Crea(string nombre, string abre, FrameworkElement icono) {
        double aire = T.Mod ? 1 : 2; var p = new DockPanel { Margin = new Thickness(0, aire, 0, aire), Background = Brushes.Transparent }; if (icono != null) { icono.Margin = new Thickness(0, 0, 8, 0); icono.VerticalAlignment = VerticalAlignment.Center; p.Children.Add(icono); }
        var n = T.Txt(T.May(nombre), 12, T.Suave); n.Margin = new Thickness(0, 0, 10, 0); V = T.Txt("Revisando", 12, T.Suave); V.HorizontalAlignment = HorizontalAlignment.Right; p.Children.Add(n); p.Children.Add(V); if (abre != null) T.Clic(p, () => Process.Start(abre)); return p; }
    public void Pon(string t, Brush c, string a) { V.Text = t; V.Foreground = c; V.ToolTip = a; }
    public void Resume() {
        var mal = P.Where(p => p.Color == T.Rojo).ToList(); var duda = P.FirstOrDefault(p => p.Color == T.Ambar); int bien = P.Count(p => p.Color == T.Verde); string t; Brush c;
        if (mal.Count > 0) { t = P.Count == 1 ? mal[0].Txt : mal.Count == P.Count ? "Falla todo" : "Falla: " + string.Join(" y ", mal.Select(p => p.N)); c = T.Rojo; } else if (duda != null) { t = P.Count == 1 ? duda.Txt : "Comprobando: " + duda.N; c = T.Ambar; }
        else if (bien == P.Count) { t = "Estable"; c = T.Verde; } else if (bien > 0) { t = "Abre bien"; c = T.Verde; } else { t = P[0].Txt; c = T.Suave; }
        Pon(t, c, string.Join("\n", P.Select(p => p.N + ": " + p.Txt + (p.Ayuda != null ? ". " + p.Ayuda : "")))); }
}

class Vigia {  // revisa cada minuto las paginas y equipos de un widget
    const string Testigo = "http://www.msftconnecttest.com/connecttest.txt";  // si esto tampoco abre, el problema es el internet de esta PC
    public readonly Sitio[] S; public bool Internet = true; public DateTime Revisado = DateTime.MinValue; DateTime proxima = DateTime.MinValue; bool revisando, parado; readonly Action listo; readonly string id;
    public Vigia(string id, IEnumerable<Conexion> l, Action listo) { this.id = id; this.listo = listo; S = l.Where(c => c.Tipo != "servidor").Select(c => new Sitio(c)).ToArray(); }
    public bool Visto { get { return Revisado != DateTime.MinValue; } }
    public void Para() { parado = true; }
    public void Tic() { if (!revisando && !parado && DateTime.Now >= proxima) Revisa(); }
    async void Revisa() {
        revisando = true;
        try {
            int n = S.Length; var cod = new int[n + 1]; var ms = new int[n + 1];
            await Task.WhenAll(Enumerable.Range(0, n + 1).Select(i => Task.Factory.StartNew(() => cod[i] = i < n ? S[i].X.Codigo(out ms[i]) : Web.Codigo(Testigo, out ms[i]), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)));
            string x = App.Simular; if (x == "servidor" || x == "internet") for (int i = 0; i < n; i++) if (S[i].X.Publica) cod[i] = 0; if (x == "internet") cod[n] = 0; if (x == "pagina" && n > 3) cod[3] = 502;
            Internet = cod[n] == 200;
            for (int i = 0; i < n; i++) { var s = S[i]; s.Codigo = cod[i]; if (s.X.Bien(cod[i])) { s.Ok = true; s.Fallos = 0; s.Ms = ms[i]; if (s.X.Publica) Internet = true; } else if (++s.Fallos >= 2) s.Ok = false; }  // un solo tropiezo no es una caida
            Revisado = DateTime.Now; if (!parado) listo();
        } catch (Exception e) { App.Anota(id, e); } finally { proxima = DateTime.Now.AddSeconds(S.Any(s => s.Fallos == 1) ? 6 : 60); revisando = false; } }
}

class Propio : Modulo {  // widget creado desde el panel de Conexiones
    class Maquina { public Conexion X; public LecturaSsh Ssh; public J D; public DateTime Llego; public Fila F, Cont; public Grid Med; public Medidor Cpu, Mem, Disco; public bool Viva { get { return D != null && (DateTime.Now - Llego).TotalSeconds < 45; } } }
    List<Maquina> maq = new List<Maquina>(); List<Fila> filas = new List<Fila>(); Vigia vigia; DateTime inicio; int cuenta; readonly string widget; Sincronia sinc;
    public static string IdDe(string w) { return "cx-" + w; }
    public Propio(string w) { widget = w; Id = IdDe(w); Nombre = w; Kanji = "監視"; Recarga(); }
    public override void Recarga() { var l = Conexion.Lista.Where(c => c.Widget == widget).ToList(); maq = l.Where(c => c.Tipo == "servidor").Select(c => new Maquina { X = c }).ToList(); vigia = new Vigia(Id, l, Vista); }
    protected override UIElement Logo() { var c = Conexion.Lista.Find(q => q.Widget == widget); if (c == null) return null; var d = c.Dibujo(20, T.Acento); d.VerticalAlignment = VerticalAlignment.Center; return d; }
    protected override void Construir() {
        foreach (var m in maq) {
            m.F = new Fila(); var f = m.F.Crea(m.X.Nombre, null, m.X.Dibujo(14, T.Suave)); f.Margin = new Thickness(0, 2, 0, 5); Cuerpo.Children.Add(f);
            m.Med = Medidor.Fila(m.Cpu = new Medidor("CPU", false), m.Mem = new Medidor("RAM", false), m.Disco = new Medidor("Disco", false)); m.Med.Margin = new Thickness(0, 0, 0, 7); m.Med.Visibility = Visibility.Collapsed; Cuerpo.Children.Add(m.Med);
            m.Cont = new Fila(); var c = m.Cont.Crea("Contenedores", null, null); c.Margin = new Thickness(0, 0, 0, 7); c.Visibility = Visibility.Collapsed; Cuerpo.Children.Add(c); }
        filas = Fila.Junta(vigia.S); sinc = null; if (filas.Count == 0) return; if (T.Eva) Cuerpo.Children.Insert(0, sinc = new Sincronia()); var s = new StackPanel();
        foreach (var f in filas) { var x = (Sitio)f.P[0]; s.Children.Add(f.Crea(f.N, x.Abre, x.X.Dibujo(14, T.Suave))); }
        Cuerpo.Children.Add(new Border { Background = T.Oscuro, CornerRadius = T.R(10), Padding = new Thickness(10, 5, 10, 6), Child = s }); }
    public override void Iniciar() {
        inicio = DateTime.Now;
        foreach (var x in maq) { var m = x; m.Ssh = m.X.Lectura(l => App.EnVentana(this, () => { m.Llego = DateTime.Now; if (l == null) return; try { m.D = J.Lee(l); } catch (FormatException) { return; } if (!App.Pausa) Vista(); })); } }
    public override void Detener() { vigia.Para(); foreach (var m in maq) { if (m.Ssh != null) m.Ssh.Para(); m.Ssh = null; } }
    public override Sincronia Ondas { get { return sinc; } }
    public override void Tic() { if (vigia.S.Length > 0 || maq.Any(m => m.X.Publica)) vigia.Tic(); if (sinc != null) sinc.Avanza(); if (++cuenta % 5 == 0) Vista(); }
    public override IEnumerable<Tronco> Enlaces() {
        yield return new Tronco { N = Nombre, L = maq.Select(m => new Enlace { Corto = m.X.Nombre, Ayuda = m.X.Nombre + "\n" + m.F.V.Text, E = m.F.V.Foreground == T.Rojo ? Enlace.Caido : m.F.V.Foreground == T.Ambar ? Enlace.Aviso : m.F.V.Foreground == T.Verde ? Enlace.Bien : Enlace.Nada }).Concat(vigia.S.Select(Enlace.De)).ToList() }; }
    public override void Repinta() { Vista(); }
    void Vista() {
        if (!Vivo) return; int mal = 0, aviso = 0, espera = 0; bool sinRed = vigia.Visto && !vigia.Internet;
        foreach (var m in maq) {
            bool v = m.Viva; m.Med.Visibility = v ? Visibility.Visible : Visibility.Collapsed; var cont = (FrameworkElement)m.Cont.V.Parent; cont.Visibility = v && m.D["cont"].Claves.Any() ? Visibility.Visible : Visibility.Collapsed;
            if (!v) { if ((DateTime.Now - inicio).TotalSeconds < 25) { espera++; m.F.Pon("Revisando", T.Suave, null); } else if (sinRed && m.X.Publica) m.F.Pon("Sin dato", T.Suave, null); else { mal++; m.F.Pon("No contesta", T.Rojo, "Para saber por qué, ábrelo en Conexiones y usa Probar"); } continue; }
            var d = m.D; m.Cpu.Pon(d["cpu"].N, d["cpu"].S + " %"); m.Mem.Pon(d["mem"].N, d["mem_gb"].S + " GB"); m.Disco.Pon(d["disco"].N, d["disco_gb"].S + " GB"); m.Mem.ToolTip = d["mem"].S + " % en uso"; m.Disco.ToolTip = d["disco"].S + " % en uso";
            var c = d["cont"]; var malos = c.Claves.Where(k => c[k].S == "enfermo").ToList(); var quietos = c.Claves.Where(k => c[k].S == "detenido").ToList(); int activos = c.Claves.Count(k => c[k].S == "bien");
            m.Cont.Pon(malos.Count > 0 ? "Falla: " + string.Join(" y ", malos) : activos + (activos == 1 ? " activo" : " activos"), malos.Count > 0 ? T.Rojo : T.Verde, quietos.Count > 0 ? "Detenidos: " + string.Join(", ", quietos) : null);
            string a = d["mem"].N >= 92 ? "Poca memoria" : d["disco"].N >= 90 ? "Disco casi lleno" : null, ay = "Encendido desde hace " + T.Tiempo(d["encendido"].N) + (d["reinicio"].Si ? "\nHay actualizaciones que esperan un reinicio" : "");
            if (malos.Count > 0) { mal++; m.F.Pon("Con fallas", T.Rojo, ay); } else if (a != null) { aviso++; m.F.Pon(a, T.Ambar, ay); } else m.F.Pon("Estable", T.Verde, ay); }
        foreach (var s in vigia.S) { s.Estado(sinRed); if (s.Color == T.Rojo) mal++; else if (s.Color == T.Ambar) aviso++; else if (s.Ok == null) espera++; } foreach (var f in filas) f.Resume(); if (sinc != null) sinc.Pon(vigia.S); Emergencia(mal == 0 ? null : string.Join(" y ", maq.Where(m => m.F.V.Foreground == T.Rojo).Select(m => m.X.Nombre + ": " + m.F.V.Text.ToLower()).Concat(vigia.S.Where(s => s.Color == T.Rojo).Select(s => s.Quien + s.Falla)).Take(2)) + (mal > 2 ? " y " + (mal - 2) + " más" : ""));
        if (mal > 0) Resume(mal == 1 ? "1 falla" : mal + " fallas", T.Rojo); else if (sinRed && (vigia.S.Any(s => s.X.Publica) || maq.Any(m => m.X.Publica))) Resume("Sin internet", T.Ambar); else if (aviso > 0) Resume("Con avisos", T.Ambar); else if (espera > 0) Resume("Revisando", T.Suave); else Resume("Todo bien", T.Verde); }
}
