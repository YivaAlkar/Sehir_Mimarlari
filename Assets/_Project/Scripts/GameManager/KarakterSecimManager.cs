using UnityEngine;
using UnityEngine.SceneManagement;
public class KarakterSecimManager : MonoBehaviour
{
    public static string seciliKarakter = "";
    public static float hizCarpani = 1f;
    public static float maliyetCarpani = 1f;
    public static float radarBonusu = 0f;
    public static float ekstraButce = 0f;
    public static float ekstraSure = 0f;
    public static bool sprintVar = false;
    private static KarakterSecimManager instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void AlkiSec()
    {
        seciliKarakter = "Alki";
        hizCarpani = 1.2f;
        maliyetCarpani = 0.85f;
        radarBonusu = 5f;
        ekstraButce = 0f;
        ekstraSure = 0f;
        sprintVar = false;
        Debug.Log("Alki secildi!");
        SceneManager.LoadScene("Level_01");
    }
    public void SeguSec()
    {
        seciliKarakter = "Segu";
        hizCarpani = 1f;
        maliyetCarpani = 1f;
        radarBonusu = 0f;
        ekstraButce = 10000f;
        ekstraSure = 5f;
        sprintVar = true;
        Debug.Log("Segu secildi!");
        SceneManager.LoadScene("Level_01");
    }
    public void GeriDon()
    {
        SceneManager.LoadScene("AnaMenu");
    }
}