using UnityEngine;
using UnityEngine.UI;


public class SettingsMenu : MonoBehaviour
{
    public GameObject mainMenu;

    public Toggle infHTog;
    public Toggle infATog;
    public Toggle infFTog;

    public GameObject NormalSelect;
    public GameObject EasySelect;
    public GameObject HardSelect;
    
    void OnEnable()
    {
        infHTog.SetIsOnWithoutNotify(SettingsManager.Instance.infHealth);
        infATog.SetIsOnWithoutNotify(SettingsManager.Instance.infAmmo);
        infFTog.SetIsOnWithoutNotify(SettingsManager.Instance.infFuel);

        DifficultyUpdate(SettingsManager.Instance.difficulty);
    }

    public void BackButton()
    {
        mainMenu.SetActive(true);
        gameObject.SetActive(false);
        SettingsManager.Instance.SaveSettings();
    }

    public void InfHealth()
    {
        SettingsManager.Instance.infHealth = infHTog.isOn;
        SettingsManager.Instance.SaveSettings();
    }

    public void infAmmo()
    {
        SettingsManager.Instance.infAmmo = infATog.isOn;
        SettingsManager.Instance.SaveSettings();
    }

    public void infFuel()
    {
        SettingsManager.Instance.infFuel = infFTog.isOn;
        SettingsManager.Instance.SaveSettings();
    }

    public void DifficultyUpdate(int diff)
    {
        SettingsManager.Instance.difficulty = diff;
        SettingsManager.Instance.SaveSettings();
        NormalSelect.SetActive(false);
        EasySelect.SetActive(false);
        HardSelect.SetActive(false);

        switch (SettingsManager.Instance.difficulty)
        {
            case 0:
                EasySelect.SetActive(true);
                break;
            case 1:
                NormalSelect.SetActive(true);   
                break;         
            case 2:
                HardSelect.SetActive(true);
                break;
        }
    }

}
