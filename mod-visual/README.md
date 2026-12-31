# DCGO Visual Mod

Plugin para BepInEx 6 (IL2CPP) que cambia el aspecto de la pantalla de partida.
No parchea métodos del juego ni lee datos de la partida: solo cambia imágenes,
colores y fuentes de la interfaz.

| Mejora (sección `[Mejoras]`) | Qué cambia |
|---|---|
| `MarcoTablero` | Marco turquesa para ti y rosa violeta para el rival |
| `Memoria` | Casillas, línea y brillo del medidor de memoria |
| `FinDeTurno` | Botón de fin de turno |
| `Nombres` | Paneles de nombre y de cartas en mano |
| `Recuadros` | Recuadros de cría y descarte |
| `Fuentes` | Oxanium en números, fases y botones |

Cada una se apaga con `false` en `Game/BepInEx/config/felipe.dcgo.visualmod.cfg`.
Si una actualización de DCGO rompe una mejora, esa se desactiva sola, lo escribe
en `Game/BepInEx/LogOutput.log` y las demás siguen.

## Compilar

Requiere el SDK de .NET 8 o posterior (`sudo pacman -S dotnet-sdk`).

    cd mod-visual/src
    dotnet build -c Release -p:GameDir=/ruta/a/DCGO/Game

`GameDir` debe ser una instalación donde BepInEx ya haya arrancado una vez, porque
se compila contra los archivos que genera en `BepInEx/interop`.

El resultado queda en `src/bin/Release/net6.0/`: `DcgoVisualMod.dll` y la carpeta `fuentes`.

## Instalar en Arch con Steam y Proton

1. Cierra DCGO y copia su carpeta completa a otro sitio, como respaldo.
2. Descarga BepInEx 6.0.0-be.794, archivo `BepInEx-Unity.IL2CPP-win-x64`, desde
   https://builds.bepinex.dev/projects/bepinex_be
3. Extráelo en `Game`, la carpeta de `DCGO.exe`. `winhttp.dll` y `BepInEx/`
   deben quedar junto a `DCGO.exe`.
4. Extrae el zip del mod sobre la carpeta de DCGO, la que contiene `Game` y
   `Assets`, y acepta reemplazar. Añade el plugin y las imágenes de `Assets/Textures`.
5. En Steam: Propiedades de DCGO > Parámetros de lanzamiento:

       WINEDLLOVERRIDES="winhttp=n,b" %command%

6. Abre DCGO con internet. El primer inicio tarda más: BepInEx descarga las
   bibliotecas de Unity y genera sus archivos.
7. Busca esta línea en `Game/BepInEx/LogOutput.log`:

       [Info   :DCGO Visual Mod] DCGO Visual Mod 0.2.0 cargado.

Prueba solo contra el bot: no se ha confirmado que el equipo de DCGO permita
plugins en partidas online.

## Desactivar o quitar

- Solo este plugin: `Activado = false` en el mismo archivo de configuración.
- Todo BepInEx: renombra `Game/winhttp.dll` a `winhttp.dll.off`.
- Quitarlo: borra de `Game` lo que venía en el zip: `BepInEx/`, `dotnet/`,
  `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` y `changelog.txt`.

## Probado

2026-12-23, DCGO 1.20.9 (Unity 2021.3.45f2) con BepInEx 6.0.0-be.794 y Wine 9.0:
las seis mejoras se aplican, también en una segunda partida seguida contra el bot.
BepInEx 794 también carga con Proton; la versión 0.2.0 falta probarla ahí.

## Fuente

Oxanium, licencia SIL OFL 1.1 (`src/fuentes/Oxanium-OFL.txt`). El archivo es el peso
600 extraído de la fuente variable original.
