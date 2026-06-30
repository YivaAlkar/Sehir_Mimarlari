using UnityEngine;
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Efekt Sesleri")]
    public AudioClip depremSesi;
    public AudioClip guclendiirmeSesi;
    public AudioClip catlakTespitSesi;
    public AudioClip shopSatinAlSesi;
    public AudioClip npcKurtarildiSesi;
    public AudioClip radarBipSesi;
    public AudioClip aramaZilSesi;

    [Header("Müzikler")]
    public AudioClip arkaplanMuzigi;
    public AudioClip anaMenuMuzigi;

    private AudioSource efektSource;     // tek seferlik sesler
    private AudioSource muzikSource;     // loop'lu müzik

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Ýki ayrý AudioSource oluþtur
        AudioSource[] kaynaklar = GetComponents<AudioSource>();
        efektSource = kaynaklar[0];

        // Ýkinci AudioSource yoksa ekle
        if (kaynaklar.Length < 2)
            muzikSource = gameObject.AddComponent<AudioSource>();
        else
            muzikSource = kaynaklar[1];

        muzikSource.loop = true;
        muzikSource.volume = 0.4f;
        muzikSource.playOnAwake = false;
    }

    // — Efekt fonksiyonlarý —
    public void SesOynat(AudioClip klip, float volume = 1f)
    {
        if (klip != null)
            efektSource.PlayOneShot(klip, volume);
    }

    public void DepremSesiOynat() => SesOynat(depremSesi, 0.8f);
    public void GuclendiirmeSesiOynat() => SesOynat(guclendiirmeSesi);
    public void CatlakTespitSesiOynat() => SesOynat(catlakTespitSesi, 0.5f);
    public void ShopSatiSesiOynat() => SesOynat(shopSatinAlSesi);
    public void NpcKurtarildiSesiOynat() => SesOynat(npcKurtarildiSesi);
    public void RadarBipSesiOynat() => SesOynat(radarBipSesi, 0.6f);
    public void AramaSesiOynat() => SesOynat(aramaZilSesi);

    // — Müzik fonksiyonlarý —
    public void ArkaplanMuzigiBaslat()
    {
        if (arkaplanMuzigi == null) return;
        muzikSource.clip = arkaplanMuzigi;
        muzikSource.Play();
    }

    public void AnaMenuMuzigiBaslat()
    {
        if (anaMenuMuzigi == null) return;
        muzikSource.clip = anaMenuMuzigi;
        muzikSource.Play();
    }

    public void MuzikDurdur()
    {
        muzikSource.Stop();
    }
}