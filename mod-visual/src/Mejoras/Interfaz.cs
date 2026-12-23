using System;
using UnityEngine;
using UnityEngine.UI;

namespace DcgoVisualMod.Mejoras;

internal sealed class MarcoTablero : Mejora
{
    public override string Clave => "MarcoTablero";
    public override string Descripcion => "Marco del tablero en turquesa (tú) y rosa violeta (rival).";

    public override void Aplicar(Transform tablero)
    {
        Pintar("Players/You/PlayMat", Estilo.TuOscuro);
        Pintar("Players/Opponent/PlayMat", Estilo.RivalOscuro);
    }

    private static void Pintar(string ruta, Color color)
    {
        GameObject go = GameObject.Find(ruta);
        MeshRenderer? marco = go == null ? null : go.GetComponent<MeshRenderer>();
        if (marco == null) throw new InvalidOperationException($"No se encontró '{ruta}'.");

        // .material crea una copia para este objeto: el material original del juego no cambia.
        Material material = marco.material;
        // El sombreador ignora el color del material, así que el color va en la textura.
        material.mainTexture = Estilo.Liso(color);
    }
}

internal sealed class Memoria : Mejora
{
    public override string Clave => "Memoria";
    public override string Descripcion => "Medidor de memoria con hexágonos oscuros y borde de color.";

    public override void Aplicar(Transform tablero)
    {
        Transform memoria = Buscar(tablero, "Memory");
        for (int i = -10; i <= 10; i++)
        {
            Transform casilla = Buscar(memoria, $"Grid (1)/{i}");
            Image fondo = Componente<Image>(casilla, "Image (1)");
            fondo.sprite = Estilo.Imagen(i == 0 ? "memoria_cero" : i < 0 ? "memoria_tu" : "memoria_rival");
            fondo.color = Color.white;
            Shadow sombra = fondo.GetComponent<Shadow>();
            if (sombra != null) sombra.effectColor = Estilo.Fondo;
        }

        // El cero original son dos mitades; la segunda ya muestra el hexágono completo.
        Componente<Image>(memoria, "Grid (1)/0/Image").enabled = false;

        Componente<Image>(memoria, "line").color = Estilo.TuOscuro;
        Componente<Image>(memoria, "line (1)").color = Estilo.RivalOscuro;
        Componente<Image>(memoria, "CurrentMemory").color = Estilo.Neutro;
    }
}

internal sealed class FinDeTurno : Mejora
{
    public override string Clave => "FinDeTurno";
    public override string Descripcion => "Botón de fin de turno con los colores de cada lado.";

    public override void Aplicar(Transform tablero)
    {
        NextPhaseButton boton = Componente<NextPhaseButton>(tablero, "Next Phase");
        Image imagen = Componente<Image>(tablero, "Next Phase/Btn_Skill00");
        bool turnoRival = imagen.sprite != null && imagen.sprite == boton.OpponentTurnSprite;

        // El juego alterna estos dos campos en cada turno.
        boton.MyTurnSprite = Estilo.Imagen("turno_tu");
        boton.OpponentTurnSprite = Estilo.Imagen("turno_rival");
        imagen.sprite = turnoRival ? boton.OpponentTurnSprite : boton.MyTurnSprite;
        imagen.color = Color.white;
        // Con el ratón encima el juego pondría su botón rojo; así solo cambia un poco el tono.
        boton.Button.transition = Selectable.Transition.ColorTint;

        Image progreso = Componente<Image>(tablero, "Next Phase/Progress_BlackMask");
        progreso.sprite = Estilo.Imagen("turno_progreso");
        progreso.color = Estilo.Neutro;
    }
}

internal sealed class Nombres : Mejora
{
    public override string Clave => "Nombres";
    public override string Descripcion => "Paneles de nombre y de cartas en mano.";

    public override void Aplicar(Transform tablero)
    {
        Panel(tablero, "YourObject/YourPlayerName/Background", "nombre_tu");
        Panel(tablero, "OpponentObject/OpponentPlayerName/Background", "nombre_rival");
        Panel(tablero, "YourObject/YourHand/YourHandCount/background", "mano_tu");
        Panel(tablero, "OpponentObject/OpponentHand/OpponentHandCount/background", "mano_rival");
    }

    private static void Panel(Transform tablero, string ruta, string imagen)
    {
        Image fondo = Componente<Image>(tablero, ruta);
        fondo.sprite = Estilo.Imagen(imagen);
        fondo.color = Color.white;
        Shadow contorno = fondo.GetComponent<Shadow>();
        if (contorno != null) contorno.enabled = false;
    }
}

internal sealed class Recuadros : Mejora
{
    public override string Clave => "Recuadros";
    public override string Descripcion => "Recuadros de cría y descarte con el color de cada lado.";

    public override void Aplicar(Transform tablero)
    {
        Lado(tablero, "Your", Estilo.Tu, Estilo.TuOscuro);
        Lado(tablero, "Opponent", Estilo.Rival, Estilo.RivalOscuro);
    }

    private static void Lado(Transform tablero, string lado, Color color, Color oscuro)
    {
        string cria = $"{lado}Object/{lado}BreedingArea/{lado}";
        Blanco(Buscar(tablero, cria + "BreedingAreaFrame"), color);
        Blanco(Buscar(tablero, cria + "DigitamaDeckFrame"), oscuro);
        Componente<Image>(tablero, $"{lado}Object/{lado}Trash/{lado}TrashFrame").color = color;
    }

    /// <summary>Cambia solo los bordes blancos: otros colores indican zonas que se pueden elegir.</summary>
    private static void Blanco(Transform marco, Color color)
    {
        for (int i = 0; i < marco.childCount; i++)
        {
            Image borde = marco.GetChild(i).GetComponent<Image>();
            if (borde != null && borde.color == Color.white) borde.color = color;
        }
    }
}
