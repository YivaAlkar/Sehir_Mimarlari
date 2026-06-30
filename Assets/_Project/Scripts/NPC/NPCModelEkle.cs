using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

public class NPCModelEkle : MonoBehaviour
{
    public GameObject[] npcModeller; // Inspector'dan modelleri ata

    [ContextMenu("NPC Modellerini Ekle")]
    void ModelleriEkle()
    {
        if (npcModeller == null || npcModeller.Length == 0)
        {
            Debug.LogError("Önce Inspector'dan NPC modelleri ata!");
            return;
        }

        int modelIndex = 0;
        foreach (Transform npc in transform)
        {
            // Zaten child modeli varsa atlat
            bool modelVar = false;
            foreach (Transform child in npc)
            {
                if (child.name != "SoruKutu")
                {
                    modelVar = true;
                    break;
                }
            }

            if (!modelVar)
            {
                GameObject model = npcModeller[modelIndex % npcModeller.Length];
                GameObject yeniModel = PrefabUtility.InstantiatePrefab(model, npc) as GameObject;
                yeniModel.transform.localPosition = Vector3.zero;
                yeniModel.transform.localRotation = Quaternion.identity;
                Debug.Log(npc.name + " modeli eklendi: " + model.name);
                modelIndex++;
            }
        }
        Debug.Log("Tüm NPC'lere model eklendi!");
    }
}
#endif