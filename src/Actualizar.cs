// Busca versiones nuevas en GitHub y las instala solo cuando el usuario lo pide. Edicion.Repo en null lo apaga.
using System; using System.Diagnostics; using System.IO; using System.IO.Compression; using System.Linq; using System.Net; using System.Security.Cryptography; using System.Threading; using System.Threading.Tasks;

static class Actualizar {
    public static string Api = "https://api.github.com/repos/" + Edicion.Repo + "/releases/latest", Origen = "https://github.com/" + Edicion.Repo + "/releases/download/";
    public static string Estado = "", Nueva; public static bool Mal, Ocupado; static string url, huella; static DateTime proxima = DateTime.Now.AddSeconds(20);
    public static bool Activo { get { return Edicion.Repo != null; } }
    public static void Tic() { if (Activo && !Ocupado && DateTime.Now >= proxima) Busca(false); }  // una vez al dia, sin molestar si falla
    static void Di(string t, bool mal) { Estado = t; Mal = mal; App.RefrescaPanel(); }

    public static async void Busca(bool pedido) {
        if (Ocupado) return; Ocupado = true; proxima = DateTime.Now.AddHours(24); if (pedido) Di("Buscando…", false); string mal = null; J j = null; int cod = 0, espera = 0;
        try { string r = await Task.Run(() => Web.Consulta(Api, null, null, out cod, out espera)); if (cod == 200) j = J.Lee(r); else mal = cod == 0 ? "No hay conexión con GitHub" : cod == 403 || cod == 429 ? "GitHub pide esperar un rato" : "GitHub contestó con el error " + cod; }
        catch (Exception e) { App.Anota("buscar version", e); mal = "No se pudo leer la respuesta de GitHub"; }
        Ocupado = false; if (mal != null) { if (pedido) Di(mal, true); return; }
        Version v; if (!Version.TryParse(j["tag_name"].S.TrimStart('v'), out v) || v <= Version.Parse(Edicion.Version)) { Nueva = null; Di(pedido ? "Tienes la última versión" : "", false); return; }
        var z = j["assets"].L.FirstOrDefault(a => a["name"].S == "widgets-escritorio.zip");
        if (z == null || !z["browser_download_url"].S.StartsWith(Origen, StringComparison.OrdinalIgnoreCase) || !z["digest"].S.StartsWith("sha256:")) { if (pedido) Di("La versión nueva todavía no está completa", true); return; }
        url = z["browser_download_url"].S; huella = z["digest"].S.Substring(7); Nueva = v.ToString(); Di("", false);
        if (App.A.Nota("version.avisada") != Nueva) { App.A.Notas["version.avisada"] = Nueva; App.A.Guarda(); if (!pedido) App.Avisa("Hay una versión nueva", "Haz clic para ver el panel y actualizar a la " + Nueva); } }

    public static async void Instala() {
        if (Ocupado || Nueva == null) return; Ocupado = true; string mal = null;
        try {
            Di("Descargando…", false); string dir = Path.Combine(Path.GetTempPath(), "widgets-escritorio-nueva"), zip = dir + ".zip", origen = url, h = huella;
            await Task.Run(() => {
                if (Directory.Exists(dir)) Directory.Delete(dir, true); Descarga(origen, zip);
                using (var s = File.OpenRead(zip)) using (var sha = SHA256.Create()) if (!string.Equals(BitConverter.ToString(sha.ComputeHash(s)).Replace("-", ""), h, StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("La descarga llegó dañada");
                ZipFile.ExtractToDirectory(zip, dir); File.Delete(zip); });
            Di("Instalando… Los widgets se reinician solos", false);
            // el instalador compila primero; solo si todo sale bien cierra este programa, lo cambia y lo vuelve a abrir
            int cod = await Task.Run(() => { using (var p = Process.Start(new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, @"WindowsPowerShell\v1.0\powershell.exe"), "-NoProfile -ExecutionPolicy Bypass -File \"" + Path.Combine(dir, "instalar.ps1") + "\" -Destino \"" + App.Dir.TrimEnd('\\') + "\" -Actualiza") { UseShellExecute = false, CreateNoWindow = true })) { p.WaitForExit(); return p.ExitCode; } });
            mal = cod == 0 ? "La instalación terminó, pero el programa no se reinició. Ciérralo y ábrelo" : "No se pudo instalar. Sigues con la versión " + Edicion.Version;
        } catch (InvalidDataException e) { App.Anota("actualizar", e); mal = "La descarga llegó dañada. Prueba otra vez"; }
        catch (WebException e) { App.Anota("actualizar", e); mal = "No se pudo descargar. Prueba más tarde"; }
        catch (Exception e) { App.Anota("actualizar", e); mal = "No se pudo actualizar. Sigues con la versión " + Edicion.Version; }
        Ocupado = false; Di(mal, true); }
    static void Descarga(string u, string f) {
        var r = (HttpWebRequest)WebRequest.Create(u); r.UserAgent = "widgets-escritorio"; r.Timeout = r.ReadWriteTimeout = 30000;
        using (var q = r.GetResponse()) using (var s = q.GetResponseStream()) using (var o = File.Create(f)) { var b = new byte[65536]; int n; long van = 0; while ((n = s.Read(b, 0, b.Length)) > 0) { if ((van += n) > 50000000) throw new InvalidDataException("Descarga demasiado grande"); o.Write(b, 0, n); } } }
}
