using System;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Unity.IL2CPP;

namespace DcgoVisualMod;

/// <summary>
/// Fase 2: comprueba que BepInEx carga en DCGO. Solo escribe en el log;
/// no aplica parches ni toca objetos del juego.
/// </summary>
[BepInPlugin(Id, Name, Version)]
public sealed class Plugin : BasePlugin
{
    public const string Id = "felipe.dcgo.visualmod";
    public const string Name = "DCGO Visual Mod";
    public const string Version = "0.1.0";

    public override void Load()
    {
        ConfigEntry<bool> enabled = Config.Bind(
            "General", "Activado", true,
            "Interruptor general del mod. Con false, el plugin carga pero no hace nada.");

        if (!enabled.Value)
        {
            Log.LogInfo($"{Name} {Version}: desactivado en la configuración.");
            return;
        }

        Log.LogInfo($"{Name} {Version} cargado. Juego: {Paths.ProcessName}, .NET {Environment.Version}.");
    }
}
