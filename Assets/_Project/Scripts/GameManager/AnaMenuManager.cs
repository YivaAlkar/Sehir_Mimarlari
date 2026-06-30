using UnityEngine;
using UnityEngine.SceneManagement;
public class AnaMenuManager : MonoBehaviour
{
    [Header("Paneller")]
    public GameObject anaMenuPanel;
    public GameObject nasýlOynanirPanel;

    [Header("Müzik")]
    public AudioSource menuMuzikSource;
    public AudioClip menuMuzigi;

    void Start()
    {
        anaMenuPanel.SetActive(true);
        nasýlOynanirPanel.SetActive(false);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Menü müziðini baþlat
        if (menuMuzikSource != null && menuMuzigi != null)
        {
            menuMuzikSource.clip = menuMuzigi;
            menuMuzikSource.loop = true;
            menuMuzikSource.volume = 0.4f;
            menuMuzikSource.Play();
        }
    }

    public void OyunuBaslat()
    {
        if (menuMuzikSource != null)
            menuMuzikSource.Stop();
        SceneManager.LoadScene("KarakterSecim");
    }

    public void NasilOynanir()
    {
        anaMenuPanel.SetActive(false);
        nasýlOynanirPanel.SetActive(true);
    }

    public void GeriDon()
    {
        anaMenuPanel.SetActive(true);
        nasýlOynanirPanel.SetActive(false);
    }

    public void OyundanCik()
    {
        Application.Quit();
    }
}