using System;
using System.Collections.Generic;
using System.IO;
using Il2CppInterop.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DcgoVisualMod.Mejoras;

/// <summary>
/// Usa Oxanium en números, fases y botones. Los nombres conservan M PLUS, que incluye japonés.
/// Los textos antiguos de Unity (Text) no aceptan un TTF externo en esta compilación, así que se
/// ocultan y se dibuja encima una copia de TextMesh Pro que repite lo que el juego escriba.
/// </summary>
internal sealed class Fuentes : Mejora
{
    private const string Archivo = "Oxanium-SemiBold.ttf";

    private static TMP_FontAsset? _fuente;

    private readonly List<(Text Original, TextMeshProUGUI Copia)> _copias = new();
    private readonly List<TMP_Text> _directos = new();

    public override string Clave => "Fuentes";
    public override string Descripcion => "Fuente Oxanium en números, fases y botones.";

    public override void Reiniciar()
    {
        base.Reiniciar();
        _copias.Clear();
        _directos.Clear();
    }

    public override void Aplicar(Transform tablero)
    {
        // Primero se busca todo: si algo falta, ningún texto cambia.
        var textos = new List<(Transform T, float Escala, float Subir)>();
        for (int i = -10; i <= 10; i++) textos.Add((Buscar(tablero, $"Memory/Grid (1)/{i}/Text"), .62f, 14f));
        foreach (string fase in new[] { "ActivePhase", "DrawPhase", "BreedingPhase", "MainPhase", "EndPhase" })
            textos.Add((Buscar(tablero, $"ShowPhase/{fase}/Text"), 1f, 0f));
        textos.Add((Buscar(tablero, "Next Phase/Btn_Skill00/Text"), 1f, 0f));

        var contadores = new List<Transform>
        {
            Buscar(tablero, "YourObject/YourTrash/TrashCountText"),
            Buscar(tablero, "OpponentObject/OpponentTrash/TrashCountText (1)"),
        };
        foreach (string lado in new[] { "Your", "Opponent" })
        {
            string objeto = $"{lado}Object/{lado}";
            textos.Add((Buscar(tablero, $"{objeto}Security/{lado}SecurityText"), .85f, 10f));
            textos.Add((Buscar(tablero, $"{objeto}Hand/{lado}HandCount/{lado}HandCountText"), .7f, 0f));
            contadores.Add(Buscar(tablero, $"{objeto}MainDeck/DeckCountText"));
            contadores.Add(Buscar(tablero, $"{objeto}BreedingArea/{lado}DigitamaDeck/DigitamaDeckCountText"));
        }

        TMP_FontAsset fuente = Cargar(Componente<TMP_Text>(tablero, "Next Phase/Btn_Skill00/Text").font);
        foreach ((Transform t, float escala, float subir) in textos) Cambiar(t, fuente, escala, subir, contador: false);
        foreach (Transform t in contadores) Cambiar(t, fuente, 1f, 0f, contador: true);
    }

    public override void Actualizar()
    {
        foreach ((Text original, TextMeshProUGUI copia) in _copias)
        {
            if (original == null || copia == null) continue;
            string texto = original.text;
            if (copia.text != texto) copia.text = texto;
        }

        // El juego vuelve a poner su fuente en algunos textos, por ejemplo al cambiar de turno.
        foreach (TMP_Text texto in _directos)
            if (texto != null && texto.font != _fuente) texto.font = _fuente;
    }

    private static TMP_FontAsset Cargar(TMP_FontAsset modelo)
    {
        if (_fuente != null) return _fuente;

        string ruta = Path.Combine(Plugin.Carpeta, "fuentes", Archivo);
        if (!File.Exists(ruta)) throw new FileNotFoundException("Falta la fuente del mod.", ruta);

        // Se crea el objeto sin su constructor normal, que haría una fuente vacía.
        var archivo = new Font(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Font>.NativeClassPtr));
        Font.Internal_CreateFontFromPath(archivo, ruta);
        archivo.hideFlags = HideFlags.HideAndDontSave;

        TMP_FontAsset fuente = TMP_FontAsset.CreateFontAsset(archivo);
        if (fuente == null || !fuente.TryAddCharacters("0123456789"))
            throw new InvalidOperationException("No se pudo crear la fuente para TextMesh Pro.");
        fuente.hideFlags = HideFlags.HideAndDontSave;
        fuente.atlasTexture.hideFlags = HideFlags.HideAndDontSave;

        // El sombreador que TMP usa por defecto no viene en el juego: se copia el material de su propia fuente.
        var material = new Material(modelo.material) { hideFlags = HideFlags.HideAndDontSave };
        material.mainTexture = fuente.atlasTexture;
        material.SetFloat("_TextureWidth", fuente.atlasWidth);
        material.SetFloat("_TextureHeight", fuente.atlasHeight);
        material.SetFloat("_GradientScale", fuente.atlasPadding + 1);
        fuente.material = material;

        // La fuente del juego queda de reserva para los caracteres que Oxanium no tiene.
        var reservas = new Il2CppSystem.Collections.Generic.List<TMP_FontAsset>();
        reservas.Add(modelo);
        fuente.fallbackFontAssetTable = reservas;
        return _fuente = fuente;
    }

    private void Cambiar(Transform t, TMP_FontAsset fuente, float escala, float subir, bool contador)
    {
        TMP_Text tmp = t.GetComponent<TMP_Text>();
        if (tmp != null)
        {
            tmp.font = fuente;
            tmp.fontSize *= escala;
            tmp.fontSizeMax *= escala;
            tmp.fontStyle = FontStyles.UpperCase;
            tmp.margin = new Vector4(0, 0, 0, 2 * subir);
            _directos.Add(tmp);
            return;
        }

        Text original = t.GetComponent<Text>();
        if (original == null) throw new InvalidOperationException($"'{t.name}' no es un texto.");

        var objeto = new GameObject("DcgoVisualMod.Texto") { layer = t.gameObject.layer };
        RectTransform caja = objeto.AddComponent<RectTransform>();
        caja.SetParent(t, false);
        caja.anchorMin = Vector2.zero;
        caja.anchorMax = Vector2.one;
        caja.offsetMin = Vector2.zero;
        caja.offsetMax = Vector2.zero;

        TextMeshProUGUI copia = objeto.AddComponent<TextMeshProUGUI>();
        copia.font = fuente;
        copia.fontSize = original.fontSize * escala;
        copia.enableWordWrapping = false;
        copia.overflowMode = TextOverflowModes.Overflow;
        copia.alignment = Alineacion(original.alignment);
        copia.margin = new Vector4(0, 0, 0, 2 * subir); // el margen inferior sube el texto
        copia.raycastTarget = false;
        copia.color = contador ? Color.white : original.color;
        copia.text = original.text;
        if (contador)
        {
            copia.fontMaterial.EnableKeyword("OUTLINE_ON");
            copia.outlineColor = Estilo.Fondo;
            copia.outlineWidth = .2f;
            copia.fontMaterial.SetFloat("_FaceDilate", .25f);
        }

        original.enabled = false;
        _copias.Add((original, copia));
    }

    private static TextAlignmentOptions Alineacion(TextAnchor anclaje) => ((int)anclaje % 3) switch
    {
        0 => TextAlignmentOptions.CaplineLeft,
        2 => TextAlignmentOptions.CaplineRight,
        _ => TextAlignmentOptions.Capline,
    };
}
