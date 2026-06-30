using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.Cinemachine;

public class DisasterManager : MonoBehaviour
{
    public static DisasterManager Instance;

    [Header("Engeller")]
    public GameObject[] engeller;

    [Header("Deprem Ayarları")]
    public float depremSuresi = 8f;

    [Header("UI")]
    public GameObject depremPanel;
    public TextMeshProUGUI depremText;
    public Button cokBtn;
    public Button kapanBtn;
    public Button tutunBtn;

    [Header("Particle")]
    public GameObject depremTozuPrefab;

    private bool depremBasladi = false;
    private int butonSirasi = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        depremPanel.SetActive(false);
        cokBtn.onClick.AddListener(() => ButonaBasildi(0));
        kapanBtn.onClick.AddListener(() => ButonaBasildi(1));
        tutunBtn.onClick.AddListener(() => ButonaBasildi(2));
    }

    public void DepremiBaşlat()
    {
        if (depremBasladi) return;
        depremBasladi = true;
        butonSirasi = 0;

        AudioManager.Instance.DepremSesiOynat();

        if (depremTozuPrefab != null)
        {
            GameObject toz = Instantiate(depremTozuPrefab,
                new Vector3(transform.position.x, 0f, transform.position.z),
                Quaternion.identity);
            Destroy(toz, 4f);
        }

        depremPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        depremText.text = "DEPREM!\nNe yapmalısın?";
        cokBtn.GetComponent<Image>().color = new Color(0.9f, 0.6f, 0.1f);
        kapanBtn.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f);
        tutunBtn.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f);

        BinaHasarUygula();

        foreach (GameObject engel in engeller)
            engel.SetActive(true);

        NPCController[] npcler = FindObjectsByType<NPCController>(FindObjectsSortMode.None);
        foreach (NPCController npc in npcler)
            npc.DepremPanigiBaşlat();

        Invoke("DepremBit", depremSuresi);
    }

    void ButonaBasildi(int butonNo)
    {
        if (butonNo != butonSirasi)
        {
            depremText.text = "Önce Çök! Sonra Kapan, sonra Tutun.\nTekrar deneyelim!";
            butonSirasi = 0;
            cokBtn.GetComponent<Image>().color = new Color(0.9f, 0.6f, 0.1f);
            kapanBtn.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f);
            tutunBtn.GetComponent<Image>().color = new Color(0.5f, 0.5f, 0.5f);
            return;
        }

        butonSirasi++;

        switch (butonSirasi)
        {
            case 1:
                depremText.text = "Coktun!\nSimdi ne yapmalısın?";
                cokBtn.GetComponent<Image>().color = new Color(0.9f, 0.6f, 0.1f);
                kapanBtn.GetComponent<Image>().color = new Color(0.9f, 0.3f, 0.1f);
                break;
            case 2:
                depremText.text = "Kapandın!\nSimdi ne yapmalısın?";
                kapanBtn.GetComponent<Image>().color = new Color(0.1f, 0.7f, 0.3f);
                tutunBtn.GetComponent<Image>().color = new Color(0.9f, 0.3f, 0.1f);
                break;
            case 3:
                depremText.text = "Harika! Cok-Kapan-Tutun!\nDeprem geciyor...";
                tutunBtn.GetComponent<Image>().color = new Color(0.1f, 0.7f, 0.3f);
                GameManager.Instance.ButceEkle(3000);
                SkorManager.Instance.SkorEkle(300, "Cok-Kapan-Tutun tamamlandi");
                BasarimManager.Instance.CokKapanTutunTamamlandi();
                break;
        }
    }

    void BinaHasarUygula()
    {
        BinaData[] binalar = FindObjectsByType<BinaData>(FindObjectsSortMode.None);
        foreach (BinaData bina in binalar)
        {
            if (bina.riskliMi && !bina.guclendirildiMi)
                bina.HasarAl();
        }
    }

    void DepremBit()
    {
        depremPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        depremBasladi = false;
        AramaManager.Instance.AramayiBaslat();
    }
}