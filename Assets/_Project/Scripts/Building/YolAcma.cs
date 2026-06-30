using UnityEngine;
using TMPro;

public class YolAcma : MonoBehaviour
{
    [Header("UI")]
    public GameObject yolAcmaText;

    [Header("Ayarlar")]
    public float etkilesimMesafesi = 4f;

    private bool panelAcik = false;
    private GameObject yakinEngel = null;

    void Update()
    {
        EngelKontrol();

        if (Input.GetKeyDown(KeyCode.E) && yakinEngel != null)
            EngelKaldir();
    }


    void Start()
    {
        if (yolAcmaText != null)
            yolAcmaText.SetActive(false);
    }

    void EngelKontrol()
    {
        Collider[] colliderlar = Physics.OverlapSphere(
            transform.position, etkilesimMesafesi
        );

        yakinEngel = null;

        foreach (Collider col in colliderlar)
        {
            if (col.CompareTag("Engel"))
            {
                yakinEngel = col.gameObject;
                if (yolAcmaText != null)
                    yolAcmaText.SetActive(true);
                return;
            }
        }

        // Engel yoksa gizle
        if (yolAcmaText != null)
            yolAcmaText.SetActive(false);
    }

    void EngelKaldir()
    {
        if (yakinEngel != null)
        {
            GameManager.Instance.ButceEkle(1000);
            GameManager.Instance.SureEkle(5);
            Destroy(yakinEngel);
            yakinEngel = null;
            Debug.Log("Engel kaldýrýldý! +1000 TL +5s");
        }

        SkorManager.Instance.SkorEkle(50, "Engel kaldirildi");
    }
}