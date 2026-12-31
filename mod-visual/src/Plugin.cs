using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using DcgoVisualMod.Mejoras;
using UnityEngine;

namespace DcgoVisualMod;

/// <summary>
/// Cambia solo el aspecto de la pantalla de partida. No parchea métodos del juego
/// ni lee datos de la partida: busca objetos de la interfaz y cambia su imagen, color o fuente.
/// </summary>
[BepInPlugin(Id, Name, Version)]
public sealed class Plugin : BasePlugin
{
    public const string Id = "felipe.dcgo.visualmod";
    public const string Name = "DCGO Visual Mod";
    public const string Version = "0.2.0";

    internal static ManualLogSource Registro { get; private set; } = null!;
    internal static string Carpeta { get; } =
        Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? Paths.PluginPath;

    public override void Load()
    {
        Registro = Log;
        ConfigEntry<bool> activado = Config.Bind(
            "General", "Activado", true, "Interruptor general del mod.");
        ConfigEntry<bool> diagnostico = Config.Bind(
            "General", "Diagnostico", false,
            "Guarda en BepInEx/dcgo-visual-diagnostico.txt la lista de elementos de la partida.");

        if (!activado.Value)
        {
            Log.LogInfo($"{Name} {Version}: desactivado en la configuración.");
            return;
        }

        var mejoras = new List<Mejora>
        {
            new MarcoTablero(), new Memoria(), new FinDeTurno(), new Nombres(), new Recuadros(), new Fuentes(),
        };
        foreach (Mejora mejora in mejoras)
            mejora.Activa = Config.Bind("Mejoras", mejora.Clave, true, mejora.Descripcion).Value;

        Bucle.Mejoras = mejoras;
        Bucle.Diagnosticar = diagnostico.Value;
        AddComponent<Bucle>();
        Log.LogInfo($"{Name} {Version} cargado.");
    }
}

/// <summary>Espera a que se abra una partida y aplica cada mejora una vez por partida.</summary>
public sealed class Bucle : MonoBehaviour
{
    internal static List<Mejora> Mejoras = new();
    internal static bool Diagnosticar;

    private const float Intervalo = 0.25f;
    private const int IntentosMaximos = 12;

    private float _proxima;
    private int _partida;

    public Bucle(IntPtr puntero) : base(puntero) { }

    private void Update()
    {
        foreach (Mejora mejora in Mejoras)
        {
            if (!mejora.Activa || !mejora.Aplicada) continue;
            try { mejora.Actualizar(); }
            catch (Exception e)
            {
                mejora.Activa = false;
                Plugin.Registro.LogWarning($"{mejora.Clave}: detenida por un error. {e}");
            }
        }

        if (Time.unscaledTime < _proxima) return;
        _proxima = Time.unscaledTime + Intervalo;

        GameObject tablero = GameObject.Find("Board UI");
        if (tablero == null) return;

        if (tablero.GetInstanceID() != _partida)
        {
            _partida = tablero.GetInstanceID();
            foreach (Mejora mejora in Mejoras) mejora.Reiniciar();
        }

        foreach (Mejora mejora in Mejoras)
        {
            if (!mejora.Activa || mejora.Aplicada) continue;
            try
            {
                mejora.Aplicar(tablero.transform);
                mejora.Aplicada = true;
                Plugin.Registro.LogInfo($"{mejora.Clave}: aplicada.");
            }
            catch (Exception e)
            {
                // Algún objeto puede tardar en existir; si sigue fallando, se apaga solo esta mejora.
                if (++mejora.Intentos < IntentosMaximos) continue;
                mejora.Activa = false;
                Plugin.Registro.LogWarning($"{mejora.Clave}: desactivada, no es compatible con esta versión de DCGO. {e}");
            }
        }

        if (Diagnosticar)
        {
            Diagnosticar = false;
            try { Diagnostico.Volcar(Path.Combine(BepInEx.Paths.BepInExRootPath, "dcgo-visual-diagnostico.txt")); }
            catch (Exception e) { Plugin.Registro.LogWarning($"Diagnóstico: {e.Message}"); }
        }
    }
}
