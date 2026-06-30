using UnityEngine;
using TMPro;
public class TahliyeManager : MonoBehaviour
{
    public static TahliyeManager Instance;
    [Header("Ayarlar")]
    public int toplamNPC = 15;
    public int toplamOncelikli = 7; // ← EKLE: 3 çocuk + 2 engelli + 2 yaşlı
    [Header("UI")]
    public TextMeshProUGUI npcSayacText;
    public TextMeshProUGUI oncelikliSayacText; // ← EKLE: ayrı UI text (opsiyonel)
    private int kurtarilanNPC = 0;
    private int kurtarilanOncelikli = 0; // ← EKLE
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        UIGuncelle();
    }
    public void TahliyeyiBaslat()
    {
        NPCController[] npcler = FindObjectsByType<NPCController>(FindObjectsSortMode.None);
        foreach (NPCController npc in npcler)
            npc.TahliyeyiBaslat();
        Debug.Log("Tahliye başladı! " + npcler.Length + " NPC aktif.");
    }
    public void NPCKurtarildi()
    {
        kurtarilanNPC++;
        Debug.Log("NPC kurtarıldı! Toplam: " + kurtarilanNPC);
        UIGuncelle();
        BasarimManager.Instance.NPCKurtarildi(kurtarilanNPC);
        if (kurtarilanNPC >= toplamNPC)
            OyunBitti();
    }
    public void OncelikliNPCKurtarildi() // ← EKLE
    {
        kurtarilanOncelikli++;
        UIGuncelle();
    }
    void UIGuncelle()
    {
        if (npcSayacText != null)
            npcSayacText.text = "Kurtarılan: " + kurtarilanNPC + "/" + toplamNPC;
        if (oncelikliSayacText != null)
            oncelikliSayacText.text = "Öncelikli: " + kurtarilanOncelikli + "/" + toplamOncelikli;
    }
    void OyunBitti()
    {
        Debug.Log("Tüm NPC'ler kurtarıldı!");
        if (KazanmaManager.Instance != null)
            KazanmaManager.Instance.OyunuBitir(kurtarilanNPC, toplamNPC);
        else
            Debug.Log("KazanmaManager bulunamadı!");
    }
}