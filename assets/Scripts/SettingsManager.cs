using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance;

    public bool infHealth = false;
    public bool infFuel = false;
    public bool infAmmo = false;

    public int difficulty = 1;
    public int ship = 1;
    public int weapon = 1;
    public int scanner = 1;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadSettings();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SaveSettings()
    {
        PlayerPrefs.SetInt("infHealth", infHealth ? 1 : 0);
        PlayerPrefs.SetInt("infFuel", infFuel ? 1 : 0);
        PlayerPrefs.SetInt("infAmmo", infAmmo ? 1 : 0);

        PlayerPrefs.SetInt("difficulty", difficulty);
        PlayerPrefs.SetInt("ship", ship);
        PlayerPrefs.SetInt("weapon", weapon);
        PlayerPrefs.SetInt("scanner", scanner);

        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        infHealth = PlayerPrefs.GetInt("infHealth", 0) == 1;
        infFuel = PlayerPrefs.GetInt("infFuel", 0) == 1;
        infAmmo = PlayerPrefs.GetInt("infAmmo", 0) == 1;

        difficulty = PlayerPrefs.GetInt("difficulty", 1);
        ship = PlayerPrefs.GetInt("ship", 1);
        weapon = PlayerPrefs.GetInt("weapon", 1);
        scanner = PlayerPrefs.GetInt("scanner", 1);
    }
}