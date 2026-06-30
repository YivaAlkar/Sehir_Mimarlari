using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GuclendiirmeUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject guclendiirmePanel;
    public TextMeshProUGUI gereksinimText;
    public TextMeshProUGUI binaAdiText;
    public Button guclendiirBtn;
    public Button kapatiBtn;

    [Header("Ayarlar")]
    public float etkilesimMesafesi = 5f;
    public LayerMask binaLayer;

    [Header("Particle")]
    public GameObject guclendiirmeIsigi;

    private BinaData seciliBina = null;
    private ShopManager shopManager;
    private bool panelAcik = false;

    void Start()
    {
        shopManager = FindObjectOfType<ShopManager>();
        guclendiirmePanel.SetActive(false);
        guclendiirBtn.onClick.AddListener(Guclendir);
        kapatiBtn.onClick.AddListener(PanelKapat);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.G) && !panelAcik)
            YakinBinaKontrol();
        if (Input.GetKeyDown(KeyCode.Escape) && panelAcik)
            PanelKapat();
    }

    void YakinBinaKontrol()
    {
        BinaData enYakinBina = null;
        float enYakinMesafe = float.MaxValue;

        Collider[] colliderlar = Physics.OverlapSphere(transform.position, etkilesimMesafesi);
        foreach (Collider col in colliderlar)
        {
            BinaData bina = col.GetComponent<BinaData>() ?? col.GetComponentInParent<BinaData>();
            if (bina != null && bina.riskliMi && !bina.guclendirildiMi)
            {
                float mesafe = Vector3.Distance(transform.position, bina.transform.position);
                if (mesafe < enYakinMesafe)
                {
                    enYakinMesafe = mesafe;
                    enYakinBina = bina;
                }
            }
        }

        if (enYakinBina != null)
        {
            seciliBina = enYakinBina;
            PanelAc(enYakinBina);
        }
    }

    void PanelAc(BinaData bina)
    {
        Debug.Log("PanelAc çağıran obje: " + this.gameObject.name);
        if (panelAcik) return;
        panelAcik = true;
        guclendiirmePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        binaAdiText.text = bina.gameObject.name;

        // Negatif değerleri sıfırla
        if (shopManager.celikGergi < 0) shopManager.celikGergi = 0;
        if (shopManager.betonDestek < 0) shopManager.betonDestek = 0;
        if (shopManager.sismikIzolator < 0) shopManager.sismikIzolator = 0;
        if (shopManager.zeminCivisi < 0) shopManager.zeminCivisi = 0;

        // Hasarlıysa onarma modu
        if (bina.hasarliMi)
        {
            gereksinimText.text = "⚠️ Bu bina hasarlı!\nÖnce onar, sonra güçlendir.\n\nElindeki Acil Tamir Kiti: " + shopManager.acilTamirKiti;
            bool kitVar = shopManager.acilTamirKiti > 0;
            guclendiirBtn.interactable = kitVar;
            guclendiirBtn.GetComponentInChildren<TextMeshProUGUI>().text = "ONAR";
            guclendiirBtn.GetComponent<Image>().color = kitVar ?
                new Color(0.9f, 0.6f, 0.1f) :
                new Color(0.5f, 0.5f, 0.5f);
        }
        else
        {
            gereksinimText.text = bina.GereksinimlerYazisi();
            guclendiirBtn.GetComponentInChildren<TextMeshProUGUI>().text = "GÜÇLENDİR";
            bool yeterli = bina.GuclendirebilirMiyim(shopManager);
            guclendiirBtn.interactable = yeterli;
            guclendiirBtn.GetComponent<Image>().color = yeterli ?
                new Color(0.18f, 0.8f, 0.44f) :
                new Color(0.5f, 0.5f, 0.5f);
        }
    }

    void Guclendir()
    {
        if (seciliBina == null) return;

        // Onarma modu
        if (seciliBina.hasarliMi)
        {
            shopManager.acilTamirKiti--;
            seciliBina.Onar();
            AudioManager.Instance.GuclendiirmeSesiOynat();
            SkorManager.Instance.SkorEkle(50, "Bina onarildi");
            Debug.Log("Bina onarıldı!");
            PanelKapat();
            return;
        }

        // Normal güçlendirme modu
        AudioManager.Instance.GuclendiirmeSesiOynat();
        BasarimManager.Instance.BinaGuclendirildi();

        if (guclendiirmeIsigi != null)
        {
            GameObject efekt = Instantiate(guclendiirmeIsigi,
                seciliBina.transform.position, Quaternion.identity);
            Destroy(efekt, 2f);
        }

        seciliBina.UrunleriKullan(shopManager);
        seciliBina.Guclendir();
        GameManager.Instance.ButceEkle(seciliBina.BonusPara);
        GameManager.Instance.SureEkle(seciliBina.BonusSure);
        Debug.Log("Bina güçlendirildi! +" + seciliBina.BonusSure + "s +" + seciliBina.BonusPara + " TL");
        SkorManager.Instance.SkorEkle(100, "Bina guclendirildi");
        PanelKapat();
    }

    void PanelKapat()
    {
        panelAcik = false;
        guclendiirmePanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        seciliBina = null;
    }
}