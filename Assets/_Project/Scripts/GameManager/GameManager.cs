using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    [Header("Oyun Ayarları")]
    public float toplamSure = 120f;
    public int baslangicButcesi = 50000;
    [Header("UI")]
    public TextMeshProUGUI sureText;
    public TextMeshProUGUI butceText;
    [Header("Intro")]
    public GameObject introPanel;
    public float introSuresi = 4f;

    private float kalanSure;
    private int mevcutButce;
    private bool oyunDevamEdiyor = false;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        kalanSure = toplamSure;
        mevcutButce = baslangicButcesi;
        UIGuncelle();
        AudioManager.Instance.ArkaplanMuzigiBaslat();

        if (introPanel != null)
        {
            introPanel.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            Invoke("IntroKapat", introSuresi);
        }
        else
        {
            oyunDevamEdiyor = true;
        }
    }

    void IntroKapat()
    {
        if (introPanel != null)
            introPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        oyunDevamEdiyor = true;
    }

    void Update()
    {
        if (!oyunDevamEdiyor) return;
        kalanSure -= Time.deltaTime;
        if (kalanSure <= 0f)
        {
            kalanSure = 0f;
            oyunDevamEdiyor = false;
            AfetBaslat();
        }
        UIGuncelle();
    }

    void UIGuncelle()
    {
        if (sureText != null)
            sureText.text = " Süre: " + Mathf.CeilToInt(kalanSure) + "s";
        if (butceText != null)
            butceText.text = "Butce: " + mevcutButce.ToString("N0") + " TL";
    }

    public bool ButceHarca(int miktar)
    {
        if (mevcutButce >= miktar)
        {
            mevcutButce -= miktar;
            UIGuncelle();
            return true;
        }
        return false;
    }

    public void ButceEkle(int miktar)
    {
        mevcutButce += miktar;
        UIGuncelle();
    }

    public void SureEkle(int saniye)
    {
        if (oyunDevamEdiyor)
            kalanSure += saniye;
    }

    public int GetButce() { return mevcutButce; }

    void AfetBaslat()
    {
        Debug.Log("AFET BAŞLIYOR!");
        AudioManager.Instance.MuzikDurdur();
        DisasterManager.Instance.DepremiBaşlat();
    }
}