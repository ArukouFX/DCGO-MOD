using System;
using UnityEngine;

namespace DcgoVisualMod;

/// <summary>Un cambio visual independiente, con su propio interruptor en la configuración.</summary>
internal abstract class Mejora
{
    public abstract string Clave { get; }
    public abstract string Descripcion { get; }

    public bool Activa { get; set; }
    public bool Aplicada { get; set; }
    public int Intentos { get; set; }

    public abstract void Aplicar(Transform tablero);

    /// <summary>Se llama en cada fotograma mientras la mejora está aplicada.</summary>
    public virtual void Actualizar() { }

    public virtual void Reiniciar()
    {
        Aplicada = false;
        Intentos = 0;
    }

    /// <summary>Busca un objeto, aunque esté oculto. Lanza una excepción si no existe.</summary>
    protected static Transform Buscar(Transform raiz, string ruta)
    {
        Transform t = raiz.Find(ruta);
        return t != null ? t : throw new InvalidOperationException($"No se encontró '{raiz.name}/{ruta}'.");
    }

    protected static T Componente<T>(Transform raiz, string ruta) where T : Component
    {
        T c = Buscar(raiz, ruta).GetComponent<T>();
        return c != null ? c : throw new InvalidOperationException($"'{raiz.name}/{ruta}' no tiene {typeof(T).Name}.");
    }
}
