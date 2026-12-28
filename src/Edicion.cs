// Que widgets trae el programa, en que orden salen y con que conexiones empieza.
using System; using System.Collections.Generic;

static class Edicion {
    // Para agregar un widget nuevo: una clase que herede de Modulo (ver README.md) y una linea aqui. Orden: una lista por columna.
    public static readonly Func<Modulo>[] Widgets = { () => new Accesos(), () => new Notificaciones() };
    public static readonly string[][] Orden = { new[] { "accesos" }, new[] { "notificaciones" } };
    public const string Fijo = null;  // nombre de un widget hecho a la medida que tambien acepte conexiones
    public static readonly string Version = "1.0.0", Repo = "dimitricu/widgets-escritorio";  // de donde salen las versiones nuevas; null: no busca
    public static List<Conexion> Fabrica() { return new List<Conexion>(); }
}
