# Overlay de TeamSpeak 6 para Windows

[English](README.md) · [Русский](README.ru.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Polski](README.pl.md) · [简体中文](README.zh-CN.md) · **Español** · [Italiano](README.it.md) · [Português (Brasil)](README.pt-BR.md) · [Türkçe](README.tr.md)

**Mira quién habla en TeamSpeak 6 sin salir del juego.** TS6 Overlay muestra a los participantes de tu canal de voz. Cuando alguien habla, su nombre aparece en negrita con un borde de color. Si hablan varias personas, se resaltan todas. Los iconos rojos indican por separado si el micrófono o el sonido están desactivados.

**[Descargar la última versión para Windows x64](https://github.com/eliora90/Overlay-TeamSpeak-6/releases/latest)** · [Licencia MIT](LICENSE)

Compatible con Windows 10 y 11 de 64 bits y con la versión beta del cliente **TeamSpeak 6.0.0-beta5.3**. Este proyecto independiente ofrece diez idiomas. La guía corresponde al overlay v1.1.1.

![Overlay de TeamSpeak 6 con un hablante y un usuario silenciado en tres niveles de transparencia](assets/screenshots/teamspeak-6-overlay.png)

## Cómo conectar el overlay a TS6

1. Abre TeamSpeak 6 en el mismo PC y entra en un canal de voz. Solo necesita instalar el programa quien quiera ver el overlay. No hace falta un bot ni permisos de administrador del servidor.
2. En los ajustes de TeamSpeak, activa **Remote Apps** y comprueba el puerto. TS6 Overlay usa **5899** de forma predeterminada. Si ya usas otra aplicación como Stream Deck, introduce en **Aplicación** el puerto que figura en TeamSpeak.
3. Descarga el EXE desde **Assets**, guárdalo en una carpeta fija y ejecútalo. La versión de Windows incluye .NET. Autoriza **TS6 Overlay** cuando TeamSpeak te lo pida.
4. Haz clic con el botón derecho en el icono del área de notificación y abre **Settings**. Cada versión nueva se inicia en inglés la primera vez. Elige **Español** en la parte superior y pulsa **Guardar**.

**Mover el panel.** Con los ajustes abiertos, arrastra cualquier nombre en el escritorio para mover toda la lista. La posición se guarda al soltar el botón del ratón. Al cerrar los ajustes se recupera el estado de bloqueo anterior.

Pulsa `Alt+T` o haz doble clic en el icono para mostrar u ocultar el panel. Para cambiarlo de sitio, selecciona **Mover la superposición**, arrastra un nombre y elige **Bloquear la superposición**.

## Personaliza la superposición

- Para dejar la pantalla libre cuando nadie habla, elige **Solo quienes hablan** y desactiva **Mostrar mensajes de estado en el juego** en **Aplicación**.
- En **Superposición** puedes ajustar el tamaño de letra, la alineación, el ancho del panel y la posición del avatar. En **Colores** se eligen los colores del texto, del hablante y del fondo. **Transparencia de etiquetas** solo afecta al fondo. Al 100 % siguen visibles los nombres, los bordes, los avatares y los iconos.
- Los cambios se ven al instante en la vista previa y en el juego. **Guardar** mantiene la ventana abierta. **Cancelar** o Esc descarta los cambios realizados desde la última vez que guardaste.

![Ajustes en español con la vista previa de la superposición y los controles de color](assets/screenshots/es-overlay.png)

## Mostrar el nombre junto al apodo

Cada jugador puede hacer clic en su propio apodo en TeamSpeak y luego en el lápiz. En el campo **Descripción** del cliente, escribe un nombre como `Ana` y guarda el cambio. Selecciona **Apodo y nombre de la descripción** en TS6 Overlay para ver `Apodo (Ana)`. Si el campo está vacío, solo aparece el apodo.

## Conexión y actualizaciones

En **Aplicación** puedes configurar el puerto, el atajo de teclado, el inicio con Windows y el paso de los clics al juego. El estado de la conexión se ve al pie de la ventana.

Pulsa **Buscar actualizaciones** para comparar tu versión con la última versión estable de GitHub. La opción **Buscar actualizaciones al iniciar** está desactivada de forma predeterminada. Si hay una actualización, pulsa **Abrir GitHub** y descarga el nuevo EXE. Cierra la versión anterior con **Salir** antes de sustituir el archivo. La instalación es manual.

![Pestaña Aplicación con el puerto de TeamSpeak y la búsqueda de actualizaciones en español](assets/screenshots/es-application.png)

## Solución de problemas y datos locales

Si la lista está vacía, revisa el puerto, la autorización y el canal de voz. Con varios servidores conectados se usa la primera conexión. Si el overlay no aparece a pantalla completa, prueba el modo de ventana sin bordes.

La conexión a TeamSpeak es local a través de `127.0.0.1`. TS6 Overlay descarga avatares y consulta GitHub al buscar actualizaciones. No envía telemetría. Los ajustes y la clave están en `%LocalAppData%\TS6Overlay\`. No compartas `apikey-<port>.bin`. Windows protege la clave con tu cuenta de usuario. Al pasar a la versión 1.1.1, es posible que TeamSpeak vuelva a pedirte permiso para TS6 Overlay.

**Cambio a la versión 1.1.1.** Desactiva el inicio automático de la versión anterior y ciérrala desde el área de notificación. Para conservar tus ajustes, copia solo `config.json` del perfil anterior a la nueva carpeta antes del primer inicio.

[Compilar desde el código fuente (en inglés)](README.md#building-from-source)

La primera versión se creó mediante vibe coding con Hermes Agent (OpenAI ChatGPT 6 Sol + DeepSeek v4 flash 0713). La actualización v1.1.1 se desarrolló en Codex con ChatGPT 6.3-Astra.

## Apoya el proyecto

Si el overlay te resulta útil y quieres dar las gracias, puedes hacer una donación. Comprueba la criptomoneda y la red antes de enviar los fondos.

**ETH · Ethereum**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```

**BTC · Bitcoin**

```
bc1q89lj338xc7m76s92mmem7am0pfa59mchcmu7ze
```

**TRX · TRON**

```
TDRiD5UBuSNdTcpq2YUsLY7ap5ePRgQNTd
```

**BNB · BNB Smart Chain (BSC)**

```
0xBF7aE1768f20e247A9bC0b0E86Dbc2B4c05f6EBD
```
