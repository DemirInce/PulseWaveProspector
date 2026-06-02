using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class WinMenu : MonoBehaviour
{
    public ListController killList;
    public ListController rockList;

    public TMP_Text Score;
    public GameObject Bonus;

    public GameObject EasyBonus;
    public GameObject MediumBonus;
    public GameObject HardBonus;

    public GameObject CheatBonus;

    public GameObject buttonShade;
    public Button returnButton;

    public List<string> messages;

    private int score = 0;

    void OnEnable()
    {
        StartCoroutine(Run());
    }

    public void AddScore(int amount)
    {
        score += amount;

        Score.text = score.ToString("000,000");
    }

    IEnumerator Run()
    {
        yield return new WaitForSeconds(1f);        
        yield return StartCoroutine(killList.Spawn(GameManager.Instance.Kills, null, 100));
        yield return StartCoroutine(rockList.Spawn(GameManager.Instance.SpawenedTargets, GameManager.Instance.ChosenTargets, 1000));

        switch (SettingsManager.Instance.difficulty)
        {
            case 0:
                EasyBonus.SetActive(true);
                break;
            case 1:
                MediumBonus.SetActive(true);
                AddScore((int)((score * 1.2f) - score));
                break;
            case 2:
                HardBonus.SetActive(true);
                AddScore((int)((score * 1.4f) - score));
                break;
        }
        
        if (GameManager.Instance.bonus)
        {
            yield return new WaitForSeconds(0.4f);        
            Bonus.SetActive(true);
            AddScore((int)((score * 1.1f) - score));
        }

        if (SettingsManager.Instance.infHealth || SettingsManager.Instance.infAmmo || SettingsManager.Instance.infFuel)
        {
            yield return new WaitForSeconds(0.4f);        
            CheatBonus.SetActive(true);
            AddScore(-score); 
        }

        buttonShade.SetActive(false);
        returnButton.enabled = true;

        if (!GameManager.Instance.bonus)
        {
            string message = messages[Random.Range(0, messages.Count)];
            MessageManager.Instance.Custom(message);

        }
    }

    public void ReturnButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScreen");
    }
}
