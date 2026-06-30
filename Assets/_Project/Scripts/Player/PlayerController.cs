using UnityEngine;
public class PlayerController : MonoBehaviour
{
    public float hareketHizi = 4f;
    public float donusHizi = 4f;
    public float ziplamаGucu = 2f;
    public float zeminMesafesi = 0.3f;

    [Header("Karakter Modelleri")]
    public GameObject alkiModel;  // ← erkek model
    public GameObject seguModel;  // ← kadın model

    private Rigidbody rb;
    private Transform kameraTransform;
    private Animator animator;
    private float gercekHiz;
    private bool sprintAktif = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        kameraTransform = Camera.main.transform;
        gercekHiz = hareketHizi * KarakterSecimManager.hizCarpani;

        // Modeli seç
        if (alkiModel != null) alkiModel.SetActive(false);
        if (seguModel != null) seguModel.SetActive(false);

        if (KarakterSecimManager.seciliKarakter == "Alki")
        {
            if (alkiModel != null)
            {
                alkiModel.SetActive(true);
                animator = alkiModel.GetComponentInChildren<Animator>();
            }
        }
        else if (KarakterSecimManager.seciliKarakter == "Segu")
        {
            if (seguModel != null)
            {
                seguModel.SetActive(true);
                animator = seguModel.GetComponentInChildren<Animator>();
            }
        }

        Debug.Log("Karakter: " + KarakterSecimManager.seciliKarakter);
        Invoke("KarakterOzellikleriniUygula", 0.1f);
    }

    void KarakterOzellikleriniUygula()
    {
        if (KarakterSecimManager.ekstraButce > 0)
            GameManager.Instance.ButceEkle((int)KarakterSecimManager.ekstraButce);
        if (KarakterSecimManager.ekstraSure > 0)
            GameManager.Instance.SureEkle((int)KarakterSecimManager.ekstraSure);

        RadarManager radar = GetComponent<RadarManager>();
        if (radar != null)
            radar.radarMenzili += KarakterSecimManager.radarBonusu;
    }

    bool YerdeMi()
    {
        return Physics.Raycast(transform.position, Vector3.down, zeminMesafesi + 1f);
    }

    void Update()
    {
        float yatay = Input.GetAxisRaw("Horizontal");
        float dikey = Input.GetAxisRaw("Vertical");
        Vector3 yon = new Vector3(yatay, 0f, dikey).normalized;

        if (KarakterSecimManager.sprintVar && Input.GetKey(KeyCode.LeftShift))
            sprintAktif = true;
        else
            sprintAktif = false;

        float anlikHiz = sprintAktif ? gercekHiz * 1.8f : gercekHiz;

        if (yon.magnitude >= 0.1f)
        {
            Vector3 ileri = kameraTransform.forward;
            Vector3 yan = kameraTransform.right;
            ileri.y = 0f;
            yan.y = 0f;
            ileri.Normalize();
            yan.Normalize();
            Vector3 hareketYonu = (ileri * dikey + yan * yatay).normalized;
            Vector3 hedefPos = rb.position + hareketYonu * anlikHiz * Time.deltaTime;
            rb.MovePosition(hedefPos);
            Quaternion hedefDonus = Quaternion.LookRotation(hareketYonu);
            rb.rotation = Quaternion.Slerp(rb.rotation, hedefDonus, donusHizi * Time.deltaTime);

            if (animator != null)
                animator.SetFloat("Speed", anlikHiz); // ← EKLE
        }
        else
        {
            if (animator != null)
                animator.SetFloat("Speed", 0f); // ← EKLE
        }

        if (Input.GetKeyDown(KeyCode.Space) && YerdeMi())
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * ziplamаGucu, ForceMode.Impulse);
        }
    }
}