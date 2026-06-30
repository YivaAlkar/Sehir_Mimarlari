using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;
public class BasarimManager : MonoBehaviour
{
    public static BasarimManager Instance;
    [Header("UI")]
    public GameObject basarimPanel;
    public TextMeshProUGUI basarimText;
    public TextMeshProUGUI basarimAltText;

    // Kazanılan başarımları kaydet
    public static List<string> kazanilanBasarimlar = new List<string>();

    private bool ilkRadar = false;
    private bool refleksUstasi = false;
    private bool ilk112 = false;
    private int guclendirilenbina = 0;
    private int kurtarilanNPC = 0;
    private int oncelikliKurtarilan = 0;      
    private int toplamOncelikli = 7;          

    void Awake()
    {
        Instance = this;
        kazanilanBasarimlar.Clear();
    }
    void Start()
    {
        if (basarimPanel != null)
            basarimPanel.SetActive(false);
    }
    public void RadarKullanildi()
    {
        if (!ilkRadar)
        {
            ilkRadar = true;
            BasarimKazan("Kaşif", "İlk kez radar kullandın!");
        }
    }
    public void BinaGuclendirildi()
    {
        guclendirilenbina++;
        if (guclendirilenbina == 3)
            BasarimKazan("Mühendis", "3 binayı güçlendirdin!");
        if (guclendirilenbina == 8)
            BasarimKazan("Baş Mühendis", "Tüm binaları güçlendirdin!");
    }
    public void CokKapanTutunTamamlandi()
    {
        if (!refleksUstasi)
        {
            refleksUstasi = true;
            BasarimKazan("Refleks Ustası", "Çök-Kapan-Tutun'u doğru yaptın!");
        }
    }
    public void Arama112Tamamlandi()
    {
        if (!ilk112)
        {
            ilk112 = true;
            BasarimKazan("Kurtarıcı", "112'yi ilk seferde doğru aradın!");
        }
    }
    public void NPCKurtarildi(int sayi)
    {
        kurtarilanNPC = sayi;
        if (kurtarilanNPC >= 18)
            BasarimKazan("Kahraman", "Tüm NPC'leri kurtardın!");
    }

    // ← BURAYA EKLE
    public void OncelikliNPCKurtarildi()
    {
        oncelikliKurtarilan++;
        if (oncelikliKurtarilan >= toplamOncelikli)
            BasarimKazan("Gerçek Kahraman", "Tüm çocuk, yaşlı ve engellileri kurtardın!");
    }

    void BasarimKazan(string baslik, string aciklama)
    {
        kazanilanBasarimlar.Add(baslik); // ← kazanma ekranı için kaydet
        Debug.Log("BAŞARIM: " + baslik);
        StartCoroutine(BasarimGoster(baslik, aciklama));
    }
    IEnumerator BasarimGoster(string baslik, string aciklama)
    {
        if (basarimPanel == null) yield break;
        basarimText.text = baslik;
        basarimAltText.text = aciklama;
        basarimPanel.SetActive(true);
        yield return new WaitForSeconds(3f);
        basarimPanel.SetActive(false);
    }
}