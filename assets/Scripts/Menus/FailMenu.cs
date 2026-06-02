using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class FailMenu : MonoBehaviour
{
    public ListController killList;

    public TMP_Text Score;

    public GameObject returnShade;
    public Button returnButton;

    public GameObject restartShade;
    public Button restartButton;

    private int score = 0;

    public List<string> messages;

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
        returnShade.SetActive(false);
        returnButton.enabled = true;
        restartShade.SetActive(false);
        restartButton.enabled = true;

        string message = messages[Random.Range(0, messages.Count)];
        MessageManager.Instance.Custom(message);
    }

    public void RestartButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("GamePlayScene");
    }

    public void ReturnButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScreen");
    }
}
