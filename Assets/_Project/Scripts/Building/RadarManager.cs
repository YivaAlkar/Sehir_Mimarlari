using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class RadarManager : MonoBehaviour
{
    [Header("Radar Ayarları")]
    public float radarMenzili = 30f;
    public float cooldownSuresi = 5f;
    [Header("UI")]
    public TextMeshProUGUI radarDurumText;
    private float kalanCooldown = 0f;
    private bool radarKullanilabilir = true;
    void Update()
    {
        if (!radarKullanilabilir)
        {
            kalanCooldown -= Time.deltaTime;
            if (kalanCooldown <= 0f)
            {
                radarKullanilabilir = true;
                kalanCooldown = 0f;
                if (radarDurumText != null)
                    radarDurumText.text = "Radar: Hazır [R]";
            }
            else
            {
                if (radarDurumText != null)
                    radarDurumText.text = "Radar: " + Mathf.CeilToInt(kalanCooldown) + "s";
            }
        }
        if (Input.GetKeyDown(KeyCode.R) && radarKullanilabilir)
        {
            RadariCalistir();
        }
    }
    void RadariCalistir()
    {
        AudioManager.Instance.RadarBipSesiOynat(); // ← EKLENDİ
        BasarimManager.Instance.RadarKullanildi();
        radarKullanilabilir = false;
        kalanCooldown = cooldownSuresi;
        if (radarDurumText != null)
            radarDurumText.text = "Radar: Taranıyor...";
        Collider[] colliderlar = Physics.OverlapSphere(transform.position, radarMenzili);
        int riskliSayi = 0;
        foreach (Collider col in colliderlar)
        {
            BinaData bina = col.GetComponent<BinaData>() ?? col.GetComponentInParent<BinaData>();
            if (bina != null)
            {
                bina.RadarVurgusunuGoster();
                if (bina.riskliMi && !bina.guclendirildiMi)
                    riskliSayi++;
            }
        }
        Debug.Log("Radar: " + riskliSayi + " riskli bina tespit edildi!");
    }
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radarMenzili);
    }
}