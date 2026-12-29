# Widgets del escritorio

Widgets para Windows que se quedan detrás de las ventanas. Un solo programa, sin nada más que instalar.

![Widgets de notificaciones, servidor, páginas y equipos de la casa, con los accesos abajo](imagenes/escritorio.png)

- **Conexiones:** vigila tus páginas web, servidores Linux y equipos de red. Tú creas los widgets desde el panel, sin programar.
- **Notificaciones:** los avisos de Windows agrupados por programa.
- **Cronómetro:** con cuenta atrás y aviso de Windows al terminar.
- **Sinapsis:** un mapa con una fila por widget y una placa por cada cosa que vigilas; las que fallan parpadean en rojo.
- **Temas Evangelion y Moderno (opcionales):** índice de sincronización de tus servicios y alarma de emergencia cuando algo falla. Se cambia en el panel, en **Tema**.
- **Accesos:** Google Drive (si lo tienes), papelera, bloquear y apagar.
- **Organizador del escritorio (opcional):** coloca los archivos nuevos junto a los widgets y aparta los iconos que queden tapados. Solo mueve iconos, nunca toca los archivos. Viene apagado.

## Instalar

Necesitas Windows 11, o Windows 10 (1809 o posterior), de 64 bits.

1. Descarga `widgets-escritorio.zip` de la [última versión](https://github.com/dimitricu/widgets-escritorio/releases/latest).
2. Descomprime el ZIP completo en una carpeta.
3. Haz doble clic en `Instalar.cmd`. Si Windows avisa que no reconoce el archivo, elige **Más información** y **Ejecutar de todas formas**.

El instalador compila el código en tu PC con lo que ya trae Windows, lo copia a `%LOCALAPPDATA%\WidgetsEscritorio` y lo deja arrancando con Windows. No pide permisos de administrador.

Para quitarlo, usa `Desinstalar.cmd`.

## Actualizar

El programa busca versiones nuevas una vez al día y te avisa, pero solo instala cuando haces clic en **Actualizar** en el panel. Tus ajustes y conexiones se conservan. Si algo falla, sigues con la versión que tenías.

También puedes descargar el ZIP nuevo y usar `Instalar.cmd` otra vez.

## Usarlo

El panel se abre solo la primera vez. Después, haz clic en el icono de cuadros junto al reloj o clic derecho en un widget. Ahí activas, ordenas y anclas los widgets, y cambias el tamaño y los colores.

![El panel de los widgets y la ventana para configurar una conexión](imagenes/panel.png)

Hay siete colores de fondo y siete de detalle para combinar:

![Los mismos widgets en cobre, azul, verde y grafito](imagenes/colores.png)

**Tu primer widget:** panel, **Conexiones**, **Agregar conexión**.

| Tipo | Qué hace | Qué te pide |
|---|---|---|
| Página web | Avisa si deja de abrir | La dirección |
| Servidor Linux | Muestra CPU, memoria, disco y contenedores | Dirección, usuario y archivo de la llave SSH |
| Equipo de red | Avisa si no responde | IP y puerto |

Usa **Probar** antes de guardar. En el servidor no se instala nada: solo necesita Python 3 y que tu llave SSH funcione sin contraseña.

**Notificaciones** aparece cuando hay avisos. Si Windows le niega el acceso, el widget te lo dice; haz clic en ese mensaje para abrir la configuración.

## Privacidad

No hay cuentas ni estadísticas. El programa solo se conecta a lo que agregues, a una página de prueba de Microsoft para saber si hay internet y a GitHub para buscar versiones nuevas. De las llaves SSH guarda la ruta, nunca la llave. No subas a internet tu `conexiones.json`: tiene tus direcciones.

## Temas Evangelion y Moderno

En el panel, en **Tema**, elige **Evangelion** o **Moderno**. Tus colores quedan guardados para cuando vuelvas a **Clásico**.

![Los widgets con el tema Evangelion: notificaciones, cronómetro, servidor, páginas y sinapsis](imagenes/evangelion.png)

- **Índice de sincronización:** qué tan rápido responden tus páginas y equipos. Contestar en menos de 0,3 segundos vale 100, a partir de 2 segundos vale 60 y una falla vale 0. Hay una onda por servicio: van juntas si todos responden parecido y se separan si alguno tarda.
- **Alarma:** si algo falla, el aviso tapa la parte de arriba de ese widget con el motivo. No cambia de tamaño ni mueve a los demás.
- **Si falta espacio en la columna,** las ondas se esconden solas y vuelven cuando caben.

![La alarma de emergencia en un widget de páginas y en el cronómetro](imagenes/evangelion-alarma.png)

### Moderno

La misma información con otro acabado: carbón y dorado, líneas con brillo, conectores en cápsula y un granulado suave.

![Los widgets con el tema Moderno: notificaciones, cronómetro, servidor, páginas y sinapsis](imagenes/moderno.png)

![La alarma del tema Moderno en un widget de páginas y en el cronómetro](imagenes/moderno-alarma.png)

Los dos temas son un homenaje de aficionado, sin relación con los dueños de Evangelion. Se inspiran en [EVA-UI](https://www.ff.bio/ui/evangelion); todo está dibujado por código, sin imágenes de la serie.

## Hacer un widget a la medida

Es C# con WPF. Compilar no necesita Visual Studio.

1. Crea `src/MiWidget.cs`:

```csharp
using System; using System.Windows.Controls;

class MiWidget : Modulo {
    TextBlock hora;
    public MiWidget() { Id = "miwidget"; Nombre = "Mi widget"; }
    protected override void Construir() { hora = T.Txt("", 28, T.Acento, true); Cuerpo.Children.Add(hora); Tic(); }
    public override void Tic() { hora.Text = DateTime.Now.ToString("HH:mm:ss"); Resume(hora.Text, T.Suave); }
}
```

2. En `src/Edicion.cs`, agrega `() => new MiWidget()` a `Widgets` y `"miwidget"` a `Orden`.
3. Ejecuta `Instalar.cmd` otra vez.

Si modificas el código, pon `Repo = null` en `src/Edicion.cs`: el botón de actualizar reemplaza el programa por la versión publicada y perderías tu widget.

`Construir()` llena el widget, `Iniciar()` y `Detener()` abren y cierran sus datos, `Tic()` corre cada segundo y `Resume()` pone el texto que se ve al contraerlo. Las piezas comunes (textos, medidores, colores) están en `src/Base.cs`.

Las fallas quedan anotadas en `errores.txt`, en la carpeta donde se instaló.

Las imágenes de esta guía usan datos inventados.

## Licencia

[MIT](LICENSE): puedes usarlo, cambiarlo y compartirlo gratis, sin garantía.
