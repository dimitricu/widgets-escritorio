// De donde salen los datos: lectura continua por SSH y consultas web en segundo plano.
using System; using System.Diagnostics; using System.IO; using System.Net; using System.Text; using System.Threading;

class LecturaSsh {  // deja una conexion abierta que manda una linea JSON cada tanto; si se corta, vuelve a intentar
    readonly string args, guion; readonly int pausa; readonly bool calma; int vacias; readonly Action<string> linea; volatile bool parar; Process p; readonly ManualResetEvent fin = new ManualResetEvent(false);
    public LecturaSsh(string llave, string quien, string orden, string opciones, string guion, int pausaSeg, Action<string> linea, bool calma = false) {
        args = Args(llave, quien, orden, opciones); this.guion = guion; this.calma = calma; pausa = pausaSeg * 1000; this.linea = linea;
        new Thread(Lee, 262144) { IsBackground = true, Name = "ssh" }.Start(); }
    public static string Args(string llave, string quien, string orden, string opciones) { return "-i \"" + llave + "\" -o IdentitiesOnly=yes -o BatchMode=yes " + opciones + " " + quien + " \"" + orden + "\""; }
    void Lee() {
        while (!parar) {
            try {
                var i = new ProcessStartInfo("ssh.exe", args) { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, StandardOutputEncoding = Encoding.UTF8 };
                var q = Process.Start(i); lock (this) { p = q; if (parar) q.Kill(); }
                try { var b = File.ReadAllBytes(guion); q.StandardInput.BaseStream.Write(b, 0, b.Length); q.StandardInput.BaseStream.Flush(); q.StandardInput.Close(); } catch (IOException) { }
                string l, antes = null; while (!parar && (l = q.StandardOutput.ReadLine()) != null) { vacias = 0; linea(l == antes ? null : l); antes = l; }  // null: sigue igual
            } catch (Exception e) { if (!parar) App.Anota("ssh", e); } finally { Mata(); }
            fin.WaitOne(calma ? pausa * (1 << Math.Min(vacias++, 3)) : pausa); } }  // calma: si no logra entrar espera cada vez mas, para que el servidor no bloquee esta PC
    void Mata() { lock (this) { if (p == null) return; try { if (!p.HasExited) p.Kill(); } catch { } p.Dispose(); p = null; } }
    public void Para() { parar = true; fin.Set(); lock (this) { try { if (p != null && !p.HasExited) p.Kill(); } catch { } } }
}

static class Web {
    static Web() { ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | (SecurityProtocolType)12288; ServicePointManager.DefaultConnectionLimit = 8; ServicePointManager.Expect100Continue = false; }
    static HttpWebRequest Pide(string url) { var r = (HttpWebRequest)WebRequest.Create(url); r.Proxy = null; r.Timeout = r.ReadWriteTimeout = 15000; r.KeepAlive = false; r.AllowAutoRedirect = false; r.UserAgent = "widgets-escritorio"; return r; }
    public static int Codigo(string url, out int ms, bool local = false) {  // 0 = no hubo respuesta o el certificado no vale; en la red de la casa se acepta el certificado propio del equipo
        var t = Stopwatch.StartNew(); int c = 0;
        try { var p = Pide(url); if (local) p.ServerCertificateValidationCallback = (a, b, d, e) => true;
            using (var r = (HttpWebResponse)p.GetResponse()) { c = (int)r.StatusCode; using (var s = r.GetResponseStream()) { var b = new byte[8192]; int n, van = 0; while ((n = s.Read(b, 0, b.Length)) > 0) if ((van += n) > 2000000 || t.ElapsedMilliseconds > 15000) { p.Abort(); break; } } } }  // una camara puede mandar video sin fin
        catch (WebException e) { var r = e.Response as HttpWebResponse; if (r != null) { c = (int)r.StatusCode; r.Close(); } } catch (IOException) { }
        ms = (int)t.ElapsedMilliseconds; return c; }
    public static string Consulta(string url, string token, string cuerpo, out int cod, out int espera) {  // cod 0: no hubo respuesta; espera: segundos que pide el servidor
        cod = espera = 0; HttpWebResponse q = null;
        try {
            var r = Pide(url); r.Accept = "application/json"; if (token != null) r.Headers["Authorization"] = "Bearer " + token;
            if (cuerpo != null) { var b = Encoding.UTF8.GetBytes(cuerpo); r.Method = "POST"; r.ContentType = "application/json"; r.ContentLength = b.Length; using (var s = r.GetRequestStream()) s.Write(b, 0, b.Length); }
            try { q = (HttpWebResponse)r.GetResponse(); } catch (WebException e) { q = e.Response as HttpWebResponse; if (q == null) return null; }
            int.TryParse(q.Headers["Retry-After"], out espera); string t; using (var s = new StreamReader(q.GetResponseStream(), Encoding.UTF8)) t = s.ReadToEnd(); cod = (int)q.StatusCode; return t;
        } catch (WebException) { return null; } catch (IOException) { return null; } finally { if (q != null) q.Close(); } }
    public static string Envia(string url, string clave, string cuerpo) {
        var r = Pide(url); r.Method = "POST"; r.ContentType = "application/json"; r.Accept = "application/json, text/event-stream"; r.Headers["Authorization"] = "Bearer " + clave;
        var b = Encoding.UTF8.GetBytes(cuerpo); r.ContentLength = b.Length; using (var s = r.GetRequestStream()) s.Write(b, 0, b.Length);
        using (var q = (HttpWebResponse)r.GetResponse()) using (var s = new StreamReader(q.GetResponseStream(), Encoding.UTF8)) return s.ReadToEnd(); }
}
