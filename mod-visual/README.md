# DCGO Visual Mod

Plugin para BepInEx 6 (IL2CPP). La versión 0.1.0 es la fase 2: solo escribe una
línea en el log para comprobar que carga. No cambia nada en el juego.

## Compilar

Requiere el SDK de .NET 8 o posterior (`sudo pacman -S dotnet-sdk`).

    cd mod-visual/src
    dotnet build -c Release

El resultado queda en `src/bin/Release/net6.0/DcgoVisualMod.dll`.

## Instalar en Arch con Steam y Proton

1. Cierra DCGO y copia su carpeta completa a otro sitio, como respaldo.
2. Descarga BepInEx 6.0.0-be.794, archivo `BepInEx-Unity.IL2CPP-win-x64`, desde
   https://builds.bepinex.dev/projects/bepinex_be
3. Extráelo en `Game`, la carpeta de `DCGO.exe`. `winhttp.dll` y `BepInEx/`
   deben quedar junto a `DCGO.exe`.
4. Copia `DcgoVisualMod.dll` (en el zip está en `BepInEx/plugins/DcgoVisualMod/`) en
   `Game/BepInEx/plugins/DcgoVisualMod/`.
5. En Steam: Propiedades de DCGO > Parámetros de lanzamiento:

       WINEDLLOVERRIDES="winhttp=n,b" %command%

6. Abre DCGO con internet. El primer inicio tarda más: BepInEx descarga las
   bibliotecas de Unity y genera sus archivos.
7. Busca esta línea en `Game/BepInEx/LogOutput.log`:

       [Info   :DCGO Visual Mod] DCGO Visual Mod 0.1.0 cargado.

Prueba solo contra el bot: no se ha confirmado que el equipo de DCGO permita
plugins en partidas online.

## Desactivar o quitar

- Solo este plugin: `Activado = false` en `Game/BepInEx/config/felipe.dcgo.visualmod.cfg`.
- Todo BepInEx: renombra `Game/winhttp.dll` a `winhttp.dll.off`.
- Quitarlo: borra de `Game` lo que venía en el zip: `BepInEx/`, `dotnet/`,
  `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version` y `changelog.txt`.

## Probado

2026-12-23, DCGO 1.20.9 (Unity 2021.3.45f2) con BepInEx 6.0.0-be.794 y Wine 9.0:
el plugin carga, su interruptor funciona y se puede empezar una partida contra
el bot. Las bibliotecas de Unity se pusieron a mano en `BepInEx/unity-libs`, así
que la descarga automática del paso 6 no se probó. Falta probarlo con Proton.
