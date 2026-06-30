using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    public static Dictionary<string, int> envanter = new Dictionary<string, int>();

    public static void UrunEkle(string urunAdi, int adet = 1)
    {
        if (envanter.ContainsKey(urunAdi))
            envanter[urunAdi] += adet;
        else
            envanter[urunAdi] = adet;
        Debug.Log(urunAdi + " envantere eklendi. Toplam: " + envanter[urunAdi]);
    }

    public static bool UrunVarMi(string urunAdi)
    {
        return envanter.ContainsKey(urunAdi) && envanter[urunAdi] > 0;
    }

    public static void UrunKullan(string urunAdi)
    {
        if (UrunVarMi(urunAdi))
            envanter[urunAdi]--;
    }

    [Header("UI")]
    public GameObject shopPanel;
    public Transform contentParent;

    [Header("Envanter")]
    public int sismikIzolator = 0;
    public int celikGergi = 0;
    public int zeminCivisi = 0;
    public int acilTamirKiti = 0;
    public int bariyer = 0;
    public int uyariLevhasi = 0;
    public int betonDestek = 0;

    private bool shopAcik = false;
    private TextMeshProUGUI[] fiyatTextleri;

    string[] isimler = {
        "Sismik Izolator",
        "Celik Gergi",
        "Zemin Civisi",
        "Acil Tamir Kiti",
        "Bariyer (x2)",
        "Uyari Levhasi",
        "Beton Destek"
    };

    string[] aciklamalar = {
        "Deprem sallanmasini %80 azaltir.",
        "Bina koselerini destekler, catlamayi %40 onler.",
        "Binayi zemine kilitler, kaymayi onler.",
        "Bant ve alci icerir, catlaklari onarir.",
        "Yola dusen engelleri iter, tahliye yolunu acar.",
        "Kacis yolunu gosterir, NPC hizini %30 arttirir.",
        "Temele dokulen beton, tum hasari %90 azaltir."
    };

    int[] fiyatlar = { 5000, 4000, 5000, 2000, 4000, 1000, 6000 };

    string[] kartRenkleri = {
        "#1A3A5C", "#2C3E50", "#6E4A1A", "#1E5631",
        "#117A65", "#784212", "#6E2F8A"
    };

    void Start()
    {
        // Envanteri sıfırla — DontDestroyOnLoad sorununu önler
        sismikIzolator = 0;
        celikGergi = 0;
        zeminCivisi = 0;
        acilTamirKiti = 0;
        bariyer = 0;
        uyariLevhasi = 0;
        betonDestek = 0;

        UrunleriOlustur();
        shopPanel.SetActive(false);
    }

    void UrunleriOlustur()
    {
        fiyatTextleri = new TextMeshProUGUI[isimler.Length];

        for (int i = 0; i < isimler.Length; i++)
        {
            int index = i;
            int gercekFiyat = Mathf.RoundToInt(fiyatlar[i] * KarakterSecimManager.maliyetCarpani);

            GameObject kart = new GameObject("Kart_" + i);
            kart.transform.SetParent(contentParent, false);

            RectTransform kartRect = kart.AddComponent<RectTransform>();
            kartRect.sizeDelta = new Vector2(0, 120);

            Image kartBg = kart.AddComponent<Image>();
            ColorUtility.TryParseHtmlString(kartRenkleri[i], out Color renk);
            kartBg.color = renk;

            LayoutElement le = kart.AddComponent<LayoutElement>();
            le.preferredHeight = 120;

            GameObject baslikObj = new GameObject("Baslik");
            baslikObj.transform.SetParent(kart.transform, false);
            TextMeshProUGUI baslik = baslikObj.AddComponent<TextMeshProUGUI>();
            baslik.text = isimler[i] + " - " + gercekFiyat.ToString("N0") + " TL";
            baslik.fontSize = 16;
            baslik.color = new Color(1f, 0.84f, 0f);
            baslik.fontStyle = FontStyles.Bold;
            fiyatTextleri[i] = baslik;
            RectTransform bRect = baslikObj.GetComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0, 1);
            bRect.anchorMax = new Vector2(1, 1);
            bRect.pivot = new Vector2(0.5f, 1);
            bRect.offsetMin = new Vector2(10, -60);
            bRect.offsetMax = new Vector2(-130, -8);

            GameObject aciklamaObj = new GameObject("Aciklama");
            aciklamaObj.transform.SetParent(kart.transform, false);
            TextMeshProUGUI aciklama = aciklamaObj.AddComponent<TextMeshProUGUI>();
            aciklama.text = aciklamalar[i];
            aciklama.fontSize = 13;
            aciklama.color = new Color(0.9f, 0.9f, 0.9f);
            RectTransform aRect = aciklamaObj.GetComponent<RectTransform>();
            aRect.anchorMin = new Vector2(0, 0);
            aRect.anchorMax = new Vector2(1, 1);
            aRect.pivot = new Vector2(0.5f, 0.5f);
            aRect.offsetMin = new Vector2(10, 8);
            aRect.offsetMax = new Vector2(-130, -45);

            GameObject btnObj = new GameObject("Btn_" + i);
            btnObj.transform.SetParent(kart.transform, false);
            Image btnImg = btnObj.AddComponent<Image>();
            btnImg.color = new Color(0.18f, 0.8f, 0.44f);
            Button btn = btnObj.AddComponent<Button>();
            RectTransform btnRect = btnObj.GetComponent<RectTransform>();
            btnRect.anchorMin = new Vector2(1, 0);
            btnRect.anchorMax = new Vector2(1, 1);
            btnRect.pivot = new Vector2(1, 0.5f);
            btnRect.offsetMin = new Vector2(-120, 15);
            btnRect.offsetMax = new Vector2(-10, -15);

            GameObject btnText = new GameObject("Text");
            btnText.transform.SetParent(btnObj.transform, false);
            TextMeshProUGUI bt = btnText.AddComponent<TextMeshProUGUI>();
            bt.text = "SATIN AL";
            bt.fontSize = 14;
            bt.color = Color.white;
            bt.alignment = TextAlignmentOptions.Center;
            RectTransform btRect = btnText.GetComponent<RectTransform>();
            btRect.anchorMin = Vector2.zero;
            btRect.anchorMax = Vector2.one;
            btRect.offsetMin = Vector2.zero;
            btRect.offsetMax = Vector2.zero;

            int fiyat = fiyatlar[i];
            btn.onClick.AddListener(() => UrunAl(fiyat, index));
        }
    }

    void UrunAl(int fiyat, int index)
    {
        int gercekFiyat = Mathf.RoundToInt(fiyat * KarakterSecimManager.maliyetCarpani);
        Debug.Log("Fiyat: " + fiyat + " Carpan: " + KarakterSecimManager.maliyetCarpani + " Gercek: " + gercekFiyat);

        if (GameManager.Instance.ButceHarca(gercekFiyat))
        {
            AudioManager.Instance.ShopSatiSesiOynat(); // ← EKLENDİ
            switch (index)
            {
                case 0: sismikIzolator++; break;
                case 1: celikGergi++; break;
                case 2: zeminCivisi++; break;
                case 3: acilTamirKiti++; break;
                case 4: bariyer++; break;
                case 5: uyariLevhasi++; break;
                case 6: betonDestek++; break;
            }
            Debug.Log(isimler[index] + " alindi! Odenen: " + gercekFiyat + " TL");
        }
        else
        {
            Debug.Log("Yetersiz butce!");
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            if (shopAcik) ShopKapat();
            else ShopAc();
        }
        if (Input.GetKeyDown(KeyCode.Escape) && shopAcik)
            ShopKapat();
    }

    public void ShopAc()
    {
        shopAcik = true;
        shopPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ShopKapat()
    {
        shopAcik = false;
        shopPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}