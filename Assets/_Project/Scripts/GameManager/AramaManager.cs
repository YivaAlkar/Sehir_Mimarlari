using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class AramaManager : MonoBehaviour
{
    public static AramaManager Instance;
    [Header("UI")]
    public GameObject aramaPanel;
    public TextMeshProUGUI ekranText;
    public TextMeshProUGUI bilgiText;
    private string girilenNumara = "";
    private bool aramaTamamlandi = false;
    void Awake()
    {
        Instance = this;
    }
    void Start()
    {
        aramaPanel.SetActive(false);
    }
    public void AramayiBaslat()
    {
        AudioManager.Instance.AramaSesiOynat(); // ← EKLENDİ
        aramaPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        girilenNumara = "";
        ekranText.text = "";
        bilgiText.text = "Acil servisi ara!\nDoğru numarayı tuşla:";
    }
    public void TusaBasildi(string tus)
    {
        if (aramaTamamlandi) return;
        if (girilenNumara.Length >= 3) return;
        girilenNumara += tus;
        ekranText.text = girilenNumara;
        if (girilenNumara.Length == 3)
        {
            if (girilenNumara == "112")
            {
                aramaTamamlandi = true;
                bilgiText.text = "✅ 112 Arandı!\nYardım yolda!";
                ekranText.color = new Color(0.1f, 0.8f, 0.3f);
                Invoke("AramayiBit", 2f);
            }
            else
            {
                bilgiText.text = "❌ Yanlış numara!\nTekrar dene!";
                ekranText.color = new Color(0.9f, 0.2f, 0.2f);
                Invoke("NumarayiSifirla", 1f);
            }
        }
    }
    public void NumarayiSifirla()
    {
        girilenNumara = "";
        ekranText.text = "";
        ekranText.color = Color.white;
        bilgiText.text = "Acil servisi ara!\nDoğru numarayı tuşla:";
    }
    void AramayiBit()
    {
        aramaPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        aramaTamamlandi = false;

        Debug.Log("AramayiBit çalıştı!");

        if (TahliyeManager.Instance != null)
        {
            TahliyeManager.Instance.TahliyeyiBaslat();
            Debug.Log("Tahliye başlatıldı!");
        }
        else
        {
            Debug.LogError("TahliyeManager bulunamadı!");
        }

        SkorManager.Instance.SkorEkle(300, "112 arama tamamlandi");
        BasarimManager.Instance.Arama112Tamamlandi();
    }
}