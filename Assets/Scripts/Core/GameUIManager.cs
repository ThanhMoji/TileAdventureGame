using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUIManager : MonoBehaviour
{
    [SerializeField] private GameObject winPopup;
    [SerializeField] private GameObject losePopup;
    [SerializeField] private GameObject pausePanel;

    public void ShowWin()
    {
        winPopup.SetActive(true);
    }

    public void ShowLose()
    {
        losePopup.SetActive(true);
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Home", LoadSceneMode.Single);
    }
    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }

    public void NextLevel()
    {
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.GoToNextLevel();
            Debug.Log("Next Level Index = " + LevelManager.Instance.CurrentLevelIndex);
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void ShowPause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }
}