using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class KazanmaManager : MonoBehaviour
{
    public static KazanmaManager Instance;
    [Header("UI")]
    public GameObject kazanmaPanel;
    public TextMeshProUGUI baslikText;
    public TextMeshProUGUI skorText;
    public TextMeshProUGUI kurtarilanText;
    public TextMeshProUGUI mesajText;
    public TextMeshProUGUI basarimlarText;
    public TextMeshProUGUI sureBilgiText;

    private float oyunBaslangicZamani;

    void Awake()
    {
        Instance = this;
        oyunBaslangicZamani = Time.time;
    }
    void Start()
    {
        kazanmaPanel.SetActive(false);
    }
    public void OyunuBitir(int kurtarilan, int toplam)
    {
        kazanmaPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        int skor = SkorManager.Instance.GetSkor();

        float gecenSure = Time.time - oyunBaslangicZamani;
        int dakika = Mathf.FloorToInt(gecenSure / 60f);
        int saniye = Mathf.FloorToInt(gecenSure % 60f);

        baslikText.text = "🎉 Tebrikler!";
        skorText.text = "Toplam Skor: " + skor;
        kurtarilanText.text = "Kurtarılan: " + kurtarilan + "/" + toplam;

        if (sureBilgiText != null)
            sureBilgiText.text = "⏱ Tamamlama Süresi: " + dakika + "dk " + saniye + "sn";

        if (kurtarilan == toplam)
            mesajText.text = "Harika! Herkesi kurtardın!\nAfet Kalkanı oldun!";
        else if (kurtarilan >= toplam / 2)
            mesajText.text = "İyi iş! Çoğunu kurtardın.\nBiraz daha pratik yap!";
        else
            mesajText.text = "Devam et! Her denemede\ndaha iyi olacaksın!";

        if (basarimlarText != null)
        {
            if (BasarimManager.kazanilanBasarimlar.Count > 0)
            {
                string basarimYazisi = "🏆 Kazanılan Başarımlar:\n";
                foreach (string b in BasarimManager.kazanilanBasarimlar)
                    basarimYazisi += "• " + b + "\n";
                basarimlarText.text = basarimYazisi;
            }
            else
            {
                basarimlarText.text = "Hiç başarım kazanılmadı.";
            }
        }
    }
    public void YenidenOyna()
    {
        BasarimManager.kazanilanBasarimlar.Clear();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}