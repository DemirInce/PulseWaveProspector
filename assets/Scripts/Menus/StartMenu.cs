using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenu : MonoBehaviour
{
    public GameObject mainMenu;

    public Outline lightOut;
    public Outline mediumOut;
    public Outline heavyOut;

    public Outline bulletOut;
    public Outline laserOut;
    public Outline rocketOut;
    public Outline fragOut;

    public Outline circleOut;
    public Outline narrowOut;
    public Outline veloOut;

    void Awake()
    {
        ShipSelect(SettingsManager.Instance.ship);
        WeaponSelect(SettingsManager.Instance.weapon);
        ScannerSelect(SettingsManager.Instance.scanner);
    }

    public void BackButton()
    {
        mainMenu.SetActive(true);
        gameObject.SetActive(false);
        SettingsManager.Instance.SaveSettings();
    }

    public void DeployButton()
    {
        SceneManager.LoadScene("GamePlayScene");
        SettingsManager.Instance.SaveSettings();
    }

    public void ShipSelect(int i)
    {
        SettingsManager.Instance.ship = i;

        lightOut.enabled = false;
        mediumOut.enabled = false;
        heavyOut.enabled = false;

        switch (i)
        {
            case 0:
                lightOut.enabled = true;
                break;
            case 1:
                mediumOut.enabled = true;
                break;
            case 2:
                heavyOut.enabled = true;
                break;
        }   
    }

    public void WeaponSelect(int i)
    {
        SettingsManager.Instance.weapon = i;

        bulletOut.enabled = false;
        laserOut.enabled = false;
        rocketOut.enabled = false;
        fragOut.enabled = false;

        switch (i)
        {
            case 0:
                bulletOut.enabled = true;
                break;
            case 1:
                laserOut.enabled = true;
                break;
            case 2:
                rocketOut.enabled = true;
                break;
            case 3:
                fragOut.enabled = true;
                break;
        }   
    }
    public void ScannerSelect(int i)
    {
        SettingsManager.Instance.scanner = i;

        circleOut.enabled = false;
        narrowOut.enabled = false;
        veloOut.enabled = false;

        switch (i)
        {
            case 0:
                circleOut.enabled = true;
                break;
            case 1:
                narrowOut.enabled = true;
                break;
            case 2:
                veloOut.enabled = true;
                break;
        }   
    }
}
