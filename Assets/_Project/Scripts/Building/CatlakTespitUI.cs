using UnityEngine;
using TMPro;
using UnityEngine.UI;
public class CatlakTespitUI : MonoBehaviour
{
    [Header("UI")]
    public GameObject tespitPanel;
    public TextMeshProUGUI binaAdiText;
    public TextMeshProUGUI saglamlikText;
    public TextMeshProUGUI durumText;
    public Button kapatiBtn;
    [Header("Ayarlar")]
    public float etkilesimMesafesi = 5f;
    private bool panelAcik = false;
    void Start()
    {
        tespitPanel.SetActive(false);
        kapatiBtn.onClick.AddListener(PanelKapat);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) && !panelAcik)
            BinaKontrol();
        if (Input.GetKeyDown(KeyCode.Escape) && panelAcik)
            PanelKapat();
    }
    void BinaKontrol()
    {
        Debug.Log("Q basildi, bina araniyor...");
        Collider[] colliderlar = Physics.OverlapSphere(
            transform.position, etkilesimMesafesi
        );
        Debug.Log("Bulunan collider sayisi: " + colliderlar.Length);
        foreach (Collider col in colliderlar)
        {
            BinaData bina = col.GetComponent<BinaData>();
            Debug.Log("Obje: " + col.gameObject.name + " BinaData: " + (bina != null));
            if (bina != null && bina.riskliMi)
            {
                PanelAc(bina);
                return;
            }
        }
    }
    void PanelAc(BinaData bina)
    {
        AudioManager.Instance.CatlakTespitSesiOynat(); // ← EKLENDİ
        panelAcik = true;
        tespitPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        binaAdiText.text = "Bina: " + bina.gameObject.name;
        if (bina.guclendirildiMi)
        {
            saglamlikText.text = "Saglamlik: %100";
            saglamlikText.color = new Color(0.1f, 0.9f, 0.4f);
            durumText.text = "Bu bina guclendirilmis!\nDepreme karsi hazir.";
            durumText.color = new Color(0.1f, 0.9f, 0.4f);
        }
        else
        {
            int saglamlik = bina.binaBoyu == BinaBoyu.Kucuk ? 40 :
                           bina.binaBoyu == BinaBoyu.Orta ? 25 : 15;
            saglamlikText.text = "Saglamlik: %" + saglamlik;
            saglamlikText.color = new Color(0.9f, 0.3f, 0.1f);
            durumText.text = "DIKKAT! Bu binada catlak var!\nGuclendirilmesi gerekiyor!";
            durumText.color = new Color(0.9f, 0.3f, 0.1f);
        }
    }
    void PanelKapat()
    {
        panelAcik = false;
        tespitPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}