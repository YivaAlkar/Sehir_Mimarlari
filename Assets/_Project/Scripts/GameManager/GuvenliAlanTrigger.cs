using UnityEngine;
using TMPro;

public class GuvenliAlanTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        NPCController npc = other.GetComponent<NPCController>();
        if (npc != null)
            npc.GuvenliAlanaUlasti();
    }
}