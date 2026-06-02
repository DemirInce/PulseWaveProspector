using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    void Update()
    {
        Transform player = GameObject.FindGameObjectWithTag("Player").transform;
        player.position = new Vector3(player.position.x, 0f, player.position.z);
    }

    public void Resume()
    {
        GameManager.Instance.UnPause();
    }
    public void QuitToDesktopButton()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }
    public void QQuitToMainmenuButtonuitButton()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MenuScreen");
    }
}
