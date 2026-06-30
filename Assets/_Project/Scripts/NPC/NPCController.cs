using UnityEngine;
using UnityEngine.AI;
public class NPCController : MonoBehaviour
{
    public enum NPCDurum { Bekliyor, Panik, Takip, Guvenli }
    public enum NPCTipi { Normal, Cocuk, Yasli, Engelli }

    [Header("Ayarlar")]
    public float algilamaMesafesi = 4f;
    [Header("NPC Tipi")]
    public NPCTipi npcTipi = NPCTipi.Normal;
    [Header("UI")]
    public GameObject soruIsaretiUI;
    public GameObject oncelikIsaretiUI; // ← Çocuk/yaşlı/engelli için ünlem işareti

    private NPCDurum durum = NPCDurum.Bekliyor;
    private NavMeshAgent agent;
    private Transform oyuncu;
    private bool aktifMi = false;
    private float panikTimer = 0f;
    private GameObject guvenliAlan;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        oyuncu = GameObject.FindGameObjectWithTag("Player").transform;
        guvenliAlan = GameObject.FindGameObjectWithTag("GuvenliAlan");

        if (soruIsaretiUI != null)
            soruIsaretiUI.SetActive(true);
        if (oncelikIsaretiUI != null)
            oncelikIsaretiUI.SetActive(false);

        // Engelli NPC daha yavaş yürür
        agent.speed = npcTipi == NPCTipi.Engelli ? 0.8f : 1f;
        agent.isStopped = false;
        InvokeRepeating("RastgeleYuru", Random.Range(0f, 3f), Random.Range(3f, 6f));
    }

    public void DepremPanigiBaşlat()
    {
        CancelInvoke("RastgeleYuru");
        durum = NPCDurum.Panik;
        agent.isStopped = false;
        // Engelli ve yaşlı daha yavaş panikler
        agent.speed = (npcTipi == NPCTipi.Engelli || npcTipi == NPCTipi.Yasli) ? 2f : 4f;
        if (soruIsaretiUI != null)
            soruIsaretiUI.SetActive(false);
        if (oncelikIsaretiUI != null)
            oncelikIsaretiUI.SetActive(false);
        RastgeleKos();
    }

    public void TahliyeyiBaslat()
    {
        CancelInvoke("RastgeleYuru");
        aktifMi = true;
        durum = NPCDurum.Bekliyor;
        agent.isStopped = true;
        agent.speed = npcTipi == NPCTipi.Engelli ? 1f : 2.5f;

        // Öncelikli NPC'ler ünlem gösterir
        if (npcTipi == NPCTipi.Normal)
        {
            if (soruIsaretiUI != null)
                soruIsaretiUI.SetActive(true);
        }
        else
        {
            if (soruIsaretiUI != null)
                soruIsaretiUI.SetActive(false);
            if (oncelikIsaretiUI != null)
                oncelikIsaretiUI.SetActive(true); // ünlem işareti
        }
    }

    void Update()
    {
        if (durum == NPCDurum.Panik)
        {
            panikTimer -= Time.deltaTime;
            if (panikTimer <= 0f)
                RastgeleKos();
            return;
        }

        if (!aktifMi) return;

        switch (durum)
        {
            case NPCDurum.Bekliyor:
                if (oyuncu != null)
                {
                    float mesafe = Vector3.Distance(transform.position, oyuncu.position);
                    if (mesafe <= algilamaMesafesi && Input.GetKeyDown(KeyCode.F))
                        TakipEt();
                }
                break;
            case NPCDurum.Takip:
                if (oyuncu != null)
                    agent.SetDestination(oyuncu.position);
                if (guvenliAlan != null)
                {
                    float guvenliMesafe = Vector3.Distance(transform.position, guvenliAlan.transform.position);
                    if (guvenliMesafe < 6f)
                        GuvenliAlanaUlasti();
                }
                break;
            case NPCDurum.Guvenli:
                agent.isStopped = true;
                break;
        }
    }

    void RastgeleYuru()
    {
        if (durum != NPCDurum.Bekliyor || aktifMi) return;
        Vector3 rastgeleYon = Random.insideUnitSphere * 5f;
        rastgeleYon += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(rastgeleYon, out hit, 5f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
    }

    void RastgeleKos()
    {
        Vector3 rastgeleYon = Random.insideUnitSphere * 8f;
        rastgeleYon += transform.position;
        NavMeshHit hit;
        if (NavMesh.SamplePosition(rastgeleYon, out hit, 8f, NavMesh.AllAreas))
            agent.SetDestination(hit.position);
        panikTimer = Random.Range(1f, 3f);
    }

    void TakipEt()
    {
        durum = NPCDurum.Takip;
        agent.isStopped = false;
        if (soruIsaretiUI != null)
            soruIsaretiUI.SetActive(false);
        if (oncelikIsaretiUI != null)
            oncelikIsaretiUI.SetActive(false);
        Debug.Log(gameObject.name + " takip ediyor! Tip: " + npcTipi);
    }

    public void GuvenliAlanaUlasti()
    {
        AudioManager.Instance.NpcKurtarildiSesiOynat();
        durum = NPCDurum.Guvenli;
        agent.isStopped = true;
        if (soruIsaretiUI != null)
            soruIsaretiUI.SetActive(false);
        if (oncelikIsaretiUI != null)
            oncelikIsaretiUI.SetActive(false);

        if (npcTipi != NPCTipi.Normal)
        {
            BasarimManager.Instance.OncelikliNPCKurtarildi();
            TahliyeManager.Instance.OncelikliNPCKurtarildi();
        }

        int puan = npcTipi == NPCTipi.Normal ? 200 :
                   npcTipi == NPCTipi.Cocuk ? 400 :
                   npcTipi == NPCTipi.Yasli ? 400 : 500;

        TahliyeManager.Instance.NPCKurtarildi();
        SkorManager.Instance.SkorEkle(puan, npcTipi + " kurtarildi");
        Debug.Log(gameObject.name + " kurtarıldı! Tip: " + npcTipi + " Puan: " + puan);
    }
}