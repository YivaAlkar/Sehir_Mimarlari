using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;

public class ColliderEkleEditor : EditorWindow
{
    [MenuItem("Tools/Secili Objelere Collider Ekle")]
    public static void ColliderEkleHepsine()
    {
        GameObject[] seciliObjeler = Selection.gameObjects;

        if (seciliObjeler.Length == 0)
        {
            Debug.LogError("Önce objeleri seç!");
            return;
        }

        int sayac = 0;
        foreach (GameObject obj in seciliObjeler)
        {
            // Zaten collider varsa atlat
            if (obj.GetComponent<Collider>() != null) continue;

            // MeshFilter varsa MeshCollider ekle
            if (obj.GetComponent<MeshFilter>() != null)
            {
                MeshCollider mc = obj.AddComponent<MeshCollider>();
                mc.convex = true;
            }
            else
            {
                // Yoksa BoxCollider ekle
                obj.AddComponent<BoxCollider>();
            }

            Undo.RegisterCompleteObjectUndo(obj, "Collider Ekle");
            sayac++;
        }

        Debug.Log(sayac + " objeye collider eklendi!");
    }
}
#endif