using UnityEngine;
using TMPro;

public class SkorManager : MonoBehaviour
{
    public static SkorManager Instance;

    [Header("UI")]
    public TextMeshProUGUI skorText;

    private int toplamSkor = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        UIGuncelle();
    }

    public void SkorEkle(int miktar, string sebep)
    {
        toplamSkor += miktar;
        UIGuncelle();
        Debug.Log("+" + miktar + " puan! Sebep: " + sebep + " | Toplam: " + toplamSkor);
    }

    public int GetSkor() { return toplamSkor; }

    void UIGuncelle()
    {
        if (skorText != null)
            skorText.text = "Skor: " + toplamSkor;
    }
}