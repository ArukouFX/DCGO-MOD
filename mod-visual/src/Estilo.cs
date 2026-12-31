using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEngine;

namespace DcgoVisualMod;

/// <summary>Paleta e imágenes compartidas por las mejoras.</summary>
internal static class Estilo
{
    public static readonly Color Tu = Rgb(0x2FE0CF);
    public static readonly Color Rival = Rgb(0xF070DC);
    public static readonly Color TuOscuro = Rgb(0x1B9A92);
    public static readonly Color RivalOscuro = Rgb(0xA04A98);
    public static readonly Color Fondo = Rgb(0x04141C);
    public static readonly Color Neutro = Rgb(0xF2FFFC);

    private static readonly Dictionary<string, Sprite> Imagenes = new();

    public static Color Rgb(int hex) =>
        new((hex >> 16 & 255) / 255f, (hex >> 8 & 255) / 255f, (hex & 255) / 255f, 1f);

    public static Texture2D Liso(Color color)
    {
        var textura = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        for (int x = 0; x < 4; x++)
            for (int y = 0; y < 4; y++)
                textura.SetPixel(x, y, color);
        textura.Apply();
        textura.hideFlags = HideFlags.HideAndDontSave;
        return textura;
    }

    public static Sprite Imagen(string nombre)
    {
        if (Imagenes.TryGetValue(nombre, out Sprite? guardada) && guardada != null) return guardada;

        using Stream datos = Assembly.GetExecutingAssembly().GetManifestResourceStream($"recursos.{nombre}.png")
            ?? throw new InvalidOperationException($"Falta la imagen '{nombre}' en el plugin.");
        using var memoria = new MemoryStream();
        datos.CopyTo(memoria);

        var textura = new Texture2D(2, 2, TextureFormat.RGBA32, true);
        if (!ImageConversion.LoadImage(textura, memoria.ToArray()))
            throw new InvalidOperationException($"No se pudo leer la imagen '{nombre}'.");
        textura.wrapMode = TextureWrapMode.Clamp;
        textura.filterMode = FilterMode.Trilinear;
        textura.hideFlags = HideFlags.HideAndDontSave;

        Sprite sprite = Sprite.Create(textura, new Rect(0, 0, textura.width, textura.height), new Vector2(.5f, .5f));
        sprite.hideFlags = HideFlags.HideAndDontSave;
        return Imagenes[nombre] = sprite;
    }
}
