using UnityEngine;
public enum BinaBoyu { Kucuk, Orta, Buyuk }
public class BinaData : MonoBehaviour
{
    [Header("Bina Özellikleri")]
    public string binaAdi = "Bina Adı";
    public bool riskliMi = false;
    public bool guclendirildiMi = false;
    public bool hasarliMi = false; // ← EKLE
    public BinaBoyu binaBoyu = BinaBoyu.Orta;
    [Header("Materyaller")]
    public Material normalMateryal;
    public Material vurguluMateryal;
    public Material guclendirilmisMateryal;
    public Material hasarliMateryal;
    private MeshRenderer[] tumMeshler;
    private Material[] orijinalMateryaller;
    public int GerekliSismik => binaBoyu == BinaBoyu.Kucuk ? 1 :
                                  binaBoyu == BinaBoyu.Orta ? 2 : 3;
    public int GerekliCelik => binaBoyu == BinaBoyu.Kucuk ? 0 :
                                     binaBoyu == BinaBoyu.Orta ? 1 : 2;
    public int GerekliBetonDestek => binaBoyu == BinaBoyu.Buyuk ? 1 : 0;
    public int BonusPara => binaBoyu == BinaBoyu.Kucuk ? 8000 : binaBoyu == BinaBoyu.Orta ? 12000 : 20000;
    public int BonusSure => binaBoyu == BinaBoyu.Kucuk ? 3 : binaBoyu == BinaBoyu.Orta ? 5 : 8;

    void Start()
    {
        tumMeshler = GetComponentsInChildren<MeshRenderer>();
        orijinalMateryaller = new Material[tumMeshler.Length];
        for (int i = 0; i < tumMeshler.Length; i++)
            orijinalMateryaller[i] = tumMeshler[i].material;
    }

    void BoyutaGoreRenkUygula()
    {
        if (normalMateryal == null || tumMeshler == null) return;
        Color renk = binaBoyu == BinaBoyu.Kucuk ? new Color(1f, 0.85f, 0.1f) :
                     binaBoyu == BinaBoyu.Orta ? new Color(1f, 0.5f, 0.1f) :
                                                  new Color(0.9f, 0.1f, 0.1f);
        foreach (MeshRenderer mesh in tumMeshler)
        {
            Material mat = new Material(mesh.material);
            mat.color = renk;
            mesh.material = mat;
        }
    }

    public void RadarVurgusunuGoster()
    {
        if (vurguluMateryal == null || tumMeshler == null) return;
        foreach (MeshRenderer mesh in tumMeshler)
            mesh.material = vurguluMateryal;
        Invoke("RadarVurgusunuGizle", 3f);
    }

    public void RadarVurgusunuGizle()
    {
        if (tumMeshler == null) return;
        if (guclendirildiMi)
        {
            if (guclendirilmisMateryal != null)
                foreach (MeshRenderer mesh in tumMeshler)
                    mesh.material = guclendirilmisMateryal;
            return;
        }
        for (int i = 0; i < tumMeshler.Length; i++)
            tumMeshler[i].material = orijinalMateryaller[i];
    }

    public void Guclendir()
    {
        guclendirildiMi = true;
        if (guclendirilmisMateryal == null || tumMeshler == null) return;
        foreach (MeshRenderer mesh in tumMeshler)
            mesh.material = guclendirilmisMateryal;
    }

    public void HasarAl()
    {
        hasarliMi = true; // ← EKLE
        if (hasarliMateryal != null && tumMeshler != null)
        {
            foreach (MeshRenderer mesh in tumMeshler)
                mesh.material = hasarliMateryal;
        }
    }

    public void Onar() // ← YENİ FONKSİYON
    {
        hasarliMi = false;
        for (int i = 0; i < tumMeshler.Length; i++)
            tumMeshler[i].material = orijinalMateryaller[i];
    }

    public string GereksinimlerYazisi()
    {
        string yazi = "Bu bina için gerekenler:\n";
        yazi += "Sismik Izolator x" + GerekliSismik + "\n";
        if (GerekliCelik > 0) yazi += "Celik Gergi x" + GerekliCelik + "\n";
        if (GerekliBetonDestek > 0) yazi += "Beton Destek x" + GerekliBetonDestek + "\n";
        yazi += "\nOdul: +" + BonusSure + "s  +" + BonusPara.ToString("N0") + " TL";
        return yazi;
    }

    public bool GuclendirebilirMiyim(ShopManager shop)
    {
        Debug.Log("Sismik gereken=" + GerekliSismik + " elimde=" + shop.sismikIzolator);
        Debug.Log("Celik gereken=" + GerekliCelik + " elimde=" + shop.celikGergi);
        Debug.Log("Beton gereken=" + GerekliBetonDestek + " elimde=" + shop.betonDestek);
        bool sismikYeterli = shop.sismikIzolator >= GerekliSismik;
        bool celikYeterli = GerekliCelik == 0 || shop.celikGergi >= GerekliCelik;
        bool betonYeterli = GerekliBetonDestek == 0 || shop.betonDestek >= GerekliBetonDestek;
        return sismikYeterli && celikYeterli && betonYeterli;
    }

    public void UrunleriKullan(ShopManager shop)
    {
        if (GerekliSismik > 0) shop.sismikIzolator -= GerekliSismik;
        if (GerekliCelik > 0) shop.celikGergi -= GerekliCelik;
        if (GerekliBetonDestek > 0) shop.betonDestek -= GerekliBetonDestek;
    }
}