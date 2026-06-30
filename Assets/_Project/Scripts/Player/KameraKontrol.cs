using UnityEngine;

public class KameraKontrol : MonoBehaviour
{
    public Transform hedef;
    public float mesafe = 7f;
    public float yukseklik = 3f;
    public float hassasiyet = 3f;
    public float minAci = -20f;
    public float maxAci = 60f;

    private float yatayAci = 0f;
    private float dikeyAci = 15f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void LateUpdate()
    {
        if (hedef == null) return;

        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");

        yatayAci += mouseX * hassasiyet;
        dikeyAci -= mouseY * hassasiyet;
        dikeyAci = Mathf.Clamp(dikeyAci, minAci, maxAci);

        Quaternion donus = Quaternion.Euler(dikeyAci, yatayAci, 0f);
        Vector3 offset = donus * new Vector3(0f, 0f, -mesafe);
        transform.position = hedef.position + Vector3.up * yukseklik + offset;
        transform.LookAt(hedef.position + Vector3.up * 1.5f);
    }
}