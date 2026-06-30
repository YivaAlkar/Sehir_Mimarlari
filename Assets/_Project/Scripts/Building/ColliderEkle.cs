using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

public class ColliderEkle : MonoBehaviour
{
    [ContextMenu("Tum Binalara Collider Ekle")]
    void ColliderEkleHepsine()
    {
        foreach (Transform bina in transform)
        {
            if (bina.GetComponent<Collider>() == null)
            {
                bina.gameObject.AddComponent<BoxCollider>();
                Debug.Log(bina.name + " collider eklendi");
            }

            // Child mesh'lere de ekle
            foreach (Transform child in bina)
            {
                if (child.GetComponent<Collider>() == null)
                {
                    child.gameObject.AddComponent<BoxCollider>();
                }
            }
        }
        Debug.Log("Tum binalara collider eklendi!");
    }
}
#endif