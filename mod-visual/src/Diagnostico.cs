using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace DcgoVisualMod;

/// <summary>Vuelca a un archivo los elementos visuales de la escena, para localizar qué cambiar.</summary>
internal static class Diagnostico
{
    // Unity recortó GetRootGameObjects y FindObjectsOfTypeAll de esta compilación: se parte de nombres conocidos.
    private static readonly string[] Raices = { "Board UI", "Game UI", "Players", "BackGround", "Main Camera" };

    public static void Volcar(string archivo)
    {
        var sb = new StringBuilder();
        foreach (string nombre in Raices)
        {
            GameObject raiz = GameObject.Find(nombre);
            if (raiz != null) Recorrer(raiz.transform, nombre, sb);
        }
        File.WriteAllText(archivo, sb.ToString());
    }

    private static void Recorrer(Transform t, string ruta, StringBuilder sb)
    {
        GameObject go = t.gameObject;
        string extra = "";
        Graphic g = go.GetComponent<Graphic>();
        if (g != null)
        {
            extra += $" [{g.GetIl2CppType().Name} color={g.color} mat={g.material?.name}]";
            Image im = go.GetComponent<Image>();
            if (im != null) extra += $" sprite={(im.sprite == null ? "-" : im.sprite.name)} tipo={im.type}";
        }

        Renderer r = go.GetComponent<Renderer>();
        if (r != null)
        {
            Material m = r.sharedMaterial;
            extra += $" [{r.GetIl2CppType().Name} mat={(m == null ? "-" : m.name)} orden={r.sortingOrder}]";
            SpriteRenderer sr = go.GetComponent<SpriteRenderer>();
            if (sr != null) extra += $" sprite={(sr.sprite == null ? "-" : sr.sprite.name)} color={sr.color}";
        }

        Shadow s = go.GetComponent<Shadow>();
        if (s != null) extra += $" sombra={s.GetIl2CppType().Name}:{s.effectColor}:{s.effectDistance}";
        if (extra.Length > 0)
            sb.AppendLine($"{(go.activeInHierarchy ? '+' : '-')} {ruta} pos={t.position} esc={t.lossyScale}{extra}");

        for (int i = 0; i < t.childCount; i++)
        {
            Transform hijo = t.GetChild(i);
            Recorrer(hijo, ruta + "/" + hijo.name, sb);
        }
    }
}
