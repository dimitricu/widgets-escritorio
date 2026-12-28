using System;using System.IO;using System.Text;using System.Drawing;using System.Threading;using System.Diagnostics;using System.Linq;
using System.Collections.Generic;using System.Runtime.InteropServices;
[ComImport, Guid("6D5140C1-7436-11CE-8034-00AA006009FA"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IServiceProvider_ { [PreserveSig] int QueryService(ref Guid s, ref Guid r, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
[ComImport, Guid("000214E2-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IShellBrowser_ {
 void a1(); void a2(); void a3(); void a4(); void a5(); void a6(); void a7(); void a8(); void a9(); void a10(); void a11(); void a12();
 [PreserveSig] int QueryActiveShellView([MarshalAs(UnmanagedType.IUnknown)] out object v); }
[StructLayout(LayoutKind.Sequential)] public struct PT { public int X, Y; }
[ComImport, Guid("1af3a467-214f-4298-908e-06b03e0b39f9"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IFolderView2_ {
 void GetCurrentViewMode(out uint m); void SetCurrentViewMode(uint m);
 void GetFolder(ref Guid r, [MarshalAs(UnmanagedType.IUnknown)] out object o);
 void Item(int i, out IntPtr pidl); void ItemCount(uint f, out int c);
 void Items(uint f, ref Guid r, [MarshalAs(UnmanagedType.IUnknown)] out object o);
 void GetSelectionMarkedItem(out int i); void GetFocusedItem(out int i);
 void GetItemPosition(IntPtr pidl, out PT p); void GetSpacing(out PT p); void GetDefaultSpacing(out PT p);
 [PreserveSig] int GetAutoArrange(); void SelectItem(int i, uint f);
 void SelectAndPositionItems(uint n, [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex=0)] IntPtr[] pidls, [In, MarshalAs(UnmanagedType.LPArray, SizeParamIndex=0)] PT[] pts, uint f);
 void SetGroupBy(IntPtr k, bool a); void GetGroupBy(IntPtr k, IntPtr a);
 void SetViewProperty(IntPtr p, IntPtr k, IntPtr v); void GetViewProperty(IntPtr p, IntPtr k, IntPtr v);
 void SetTileViewProperties(IntPtr p, string s); void SetExtendedTileViewProperties(IntPtr p, string s);
 void SetText(int t, string s); void SetCurrentFolderFlags(uint m, uint f); void GetCurrentFolderFlags(out uint f);
}
[ComImport, Guid("000214E6-0000-0000-C000-000000000046"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
public interface IShellFolder_ {
 void ParseDisplayName(); void EnumObjects(); void BindToObject(); void BindToStorage(); void CompareIDs(); void CreateViewObject(); void GetAttributesOf(); void GetUIObjectOf();
 void GetDisplayNameOf(IntPtr pidl, uint f, IntPtr strret); }

// Organizador del escritorio: coloca los archivos nuevos junto a los widgets, estilo Mac, y aparta los
// iconos que queden tapados. Solo cambia posiciones de iconos, nunca toca los archivos.
static class Organizador {
 [DllImport("shlwapi.dll", CharSet=CharSet.Unicode)] static extern int StrRetToBuf(IntPtr s, IntPtr p, StringBuilder b, int c);
 class Icono { public string N; public IntPtr P; public Point Pos; }
 class Ido { public Point Pos; public DateTime Cuando; }
 public static volatile Rectangle[] Propios = new Rectangle[0], Reservas = new Rectangle[0];  // donde estan los widgets de este programa
 static string Estado { get { return Path.Combine(App.Datos, "posiciones.txt"); } }
 static Dictionary<string,Point> conocidos; static Dictionary<string,Ido> idos = new Dictionary<string,Ido>(); static string guardado = "";

 public static void Arranca() { var h = new Thread(Vigila, 524288) { IsBackground = true, Name = "organizador" }; h.SetApartmentState(ApartmentState.STA); h.Start(); }
 static void Vigila() {
  using (var m = new Mutex(false, "OrganizadorEscritorio")) {  // si el organizador anterior sigue abierto, espera a que se cierre
   try { m.WaitOne(); } catch (AbandonedMutexException) {}
   Thread.Sleep(8000); Cargar();  // primero que los widgets tomen su sitio
   while (true) {
    int espera = 2000;
    try { if (!App.A.Organizar) { conocidos = null; idos.Clear(); espera = 5000; } else if (W32.PantallaCompleta(Principal().Todo)) espera = 8000; else if (!Ocupado()) Pasada(); }
    catch (Exception e) { App.Anota("organizador", e); espera = 30000; }
    Thread.Sleep(espera); } } }
 static W32.MI Principal() { return W32.Pantallas()[0]; }
 static bool Ocupado() {  // no mover nada mientras se arrastra algo o se escribe el nombre de un icono
  if (((W32.GetAsyncKeyState(1) | W32.GetAsyncKeyState(2)) & 0x8000) != 0) return true;
  if (!W32.EsEscritorio(W32.GetForegroundWindow())) return false;
  var g = new W32.GTI(); g.cb = Marshal.SizeOf(typeof(W32.GTI)); return W32.GetGUIThreadInfo(0, ref g) && W32.Clase(g.foc) == "Edit"; }

 static IFolderView2_ Vista(List<object> com) {
  object swo = Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("9BA05972-F6A8-11CF-A442-00A0C90A8F39"))); com.Add(swo);
  dynamic sw = swo; object loc = 0, root = null; int hwnd;
  object d = sw.FindWindowSW(ref loc, ref root, 8, out hwnd, 1); if (d == null) return null; com.Add(d);
  Guid s = new Guid("4C96BE40-915C-11CF-99D3-00AA004AE837"), i = new Guid("000214E2-0000-0000-C000-000000000046");
  object o; Marshal.ThrowExceptionForHR(((IServiceProvider_)d).QueryService(ref s, ref i, out o)); com.Add(o);
  object v; Marshal.ThrowExceptionForHR(((IShellBrowser_)o).QueryActiveShellView(out v)); com.Add(v);
  return (IFolderView2_)v; }

 static void Pasada() {
  var com = new List<object>(); var iconos = new List<Icono>();
  try {
   var v = Vista(com); if (v == null) return;
   if (v.GetAutoArrange() == 0) return; // con "organizar automaticamente" manda Windows
   PT sp; v.GetSpacing(out sp); int n; v.ItemCount(2, out n); if (n == 0 || sp.X < 20 || sp.Y < 20) return;
   Guid g = new Guid("000214E6-0000-0000-C000-000000000046"); object fo; v.GetFolder(ref g, out fo); com.Add(fo); var sf = (IShellFolder_)fo;
   for (int k = 0; k < n; k++) {
    IntPtr p; v.Item(k, out p); var ic = new Icono { P = p }; iconos.Add(ic); PT q; v.GetItemPosition(p, out q);
    IntPtr sr = Marshal.AllocCoTaskMem(600); var b = new StringBuilder(1024);
    try { sf.GetDisplayNameOf(p, 0x8000, sr); StrRetToBuf(sr, p, b, 1024); } finally { Marshal.FreeCoTaskMem(sr); }
    ic.N = b.ToString(); ic.Pos = new Point(q.X, q.Y); }
   Colocar(v, iconos, sp.X, sp.Y);
   Guardar(iconos);
  } finally {
   foreach (var i in iconos) Marshal.FreeCoTaskMem(i.P);
   for (int k = com.Count - 1; k >= 0; k--) if (com[k] != null) try { Marshal.ReleaseComObject(com[k]); } catch {} } }

 static int Mod(int a, int b) { return ((a % b) + b) % b; }
 static void Colocar(IFolderView2_ v, List<Icono> iconos, int sx, int sy) {
  var ahora = DateTime.Now; var u = Principal().Util; int vx = W32.GetSystemMetrics(76), vy = W32.GetSystemMetrics(77);
  // las posiciones de los iconos se cuentan desde la esquina del conjunto de pantallas
  var area = Rectangle.FromLTRB(u.L - vx, u.T - vy, u.R - vx, u.B - vy); var widgets = Propios.Select(w => new Rectangle(w.X - vx, w.Y - vy, w.Width, w.Height)).ToArray();
  if (conocidos == null) { conocidos = new Dictionary<string,Point>(); foreach (var i in iconos) conocidos[i.N] = i.Pos; }
  var presentes = new HashSet<string>(); foreach (var i in iconos) presentes.Add(i.N);
  foreach (var c in conocidos) if (!presentes.Contains(c.Key)) idos[c.Key] = new Ido { Pos = c.Value, Cuando = ahora };
  foreach (var k in new List<string>(idos.Keys)) if ((ahora - idos[k].Cuando).TotalSeconds > 60) idos.Remove(k);

  int ox = Mod(iconos[0].Pos.X, sx), oy = Mod(iconos[0].Pos.Y, sy); ox += (area.Left - ox + sx - 1 - 8) / sx * sx; oy += Math.Max(0, area.Top - oy + sy - 1) / sy * sy;  // primera celda dentro del area libre
  Func<Point,Rectangle> caja = p => new Rectangle(p.X + 6, p.Y + 2, sx - 12, sy - 27);
  Func<Point,Point,bool> misma = (a, b) => Math.Abs(a.X - b.X) < sx / 2 && Math.Abs(a.Y - b.Y) < sy / 2;
  Func<Point,bool> tapada = p => { var c = caja(p); foreach (var w in widgets) if (w.IntersectsWith(c)) return true; return false; };

  // Celdas de derecha a izquierda; primero las columnas sin ningun widget.
  var libres = new List<Point>(); var resto = new List<Point>();
  for (int x = ox + ((area.Right - sx - ox) / sx) * sx; x >= area.Left; x -= sx) {
   bool col = false; foreach (var w in widgets) if (x < w.Right && x + sx > w.Left) col = true; foreach (var w in Reservas) if (x < w.Right - vx && x + sx > w.Left - vx) col = true;
   for (int y = oy; y + sy <= area.Bottom; y += sy) { var p = new Point(x, y); if (!col) libres.Add(p); else if (!tapada(p)) resto.Add(p); } }
  libres.AddRange(resto);

  var nuevos = new List<Icono>(); var destino = new Dictionary<Icono,Point>();
  foreach (var i in iconos) {
   if (conocidos.ContainsKey(i.N)) continue;
   Ido prev; if (idos.TryGetValue(i.N, out prev)) { idos.Remove(i.N); if (!misma(prev.Pos, i.Pos)) destino[i] = prev.Pos; continue; } // guardado de nuevo: vuelve a su sitio
   bool renombrado = false; foreach (var d in idos) if (misma(d.Value.Pos, i.Pos)) { idos.Remove(d.Key); renombrado = true; break; }
   if (!renombrado) nuevos.Add(i); }

  // Windows pone lo nuevo en los primeros huecos desde arriba a la izquierda. Si esta en otro
  // sitio es porque la persona lo solto ahi, y se respeta.
  if (nuevos.Count > 0) {
   var huecos = new List<Point>();
   for (int x = ox; x + sx <= area.Right && huecos.Count < nuevos.Count; x += sx)
    for (int y = oy; y + sy <= area.Bottom && huecos.Count < nuevos.Count; y += sy) {
     var p = new Point(x, y); bool usado = false;
     foreach (var i in iconos) if (!nuevos.Contains(i) && misma(i.Pos, p)) usado = true;
     if (!usado) huecos.Add(p); }
   foreach (var i in nuevos) foreach (var h in huecos) if (misma(h, i.Pos)) { destino[i] = new Point(-1, -1); break; } }
  foreach (var i in iconos) if (tapada(destino.ContainsKey(i) && destino[i].X >= 0 ? destino[i] : i.Pos)) destino[i] = new Point(-1, -1);
  if (destino.Count == 0) return;

  var ocupadas = new List<Point>(); foreach (var i in iconos) if (!destino.ContainsKey(i)) ocupadas.Add(i.Pos); else if (destino[i].X >= 0) ocupadas.Add(destino[i]);
  var ps = new List<IntPtr>(); var pts = new List<PT>();
  foreach (var i in iconos) { Point d; if (!destino.TryGetValue(i, out d)) continue;
   if (d.X < 0) { bool hay = false; foreach (var c in libres) { if (ocupadas.Exists(o => misma(o, c))) continue; d = c; hay = true; break; }
    if (!hay) continue; ocupadas.Add(d); }
   ps.Add(i.P); pts.Add(new PT { X = d.X, Y = d.Y }); i.Pos = d; }
  if (ps.Count > 0) v.SelectAndPositionItems((uint)ps.Count, ps.ToArray(), pts.ToArray(), 0x80); }

 static void Cargar() {
  if (!File.Exists(Estado)) return; conocidos = new Dictionary<string,Point>();
  foreach (var l in File.ReadAllLines(Estado)) { var a = l.Split('\t'); int x, y; if (a.Length == 3 && int.TryParse(a[0], out x) && int.TryParse(a[1], out y)) conocidos[a[2]] = new Point(x, y); } }
 static void Guardar(List<Icono> iconos) {
  conocidos = new Dictionary<string,Point>(); var b = new StringBuilder();
  foreach (var i in iconos) { conocidos[i.N] = i.Pos; b.Append(i.Pos.X).Append('\t').Append(i.Pos.Y).Append('\t').Append(i.N).Append("\r\n"); }
  if (b.ToString() != guardado) { File.WriteAllText(Estado, b.ToString()); guardado = b.ToString(); } }
}
