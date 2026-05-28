using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayButtonHandler : MonoBehaviour
{
    public void Play()
    {
        int highestUnlockedLevel = PlayerPrefs.GetInt("HighestUnlockedLevel", 0);

        PlayerPrefs.SetInt("CurrentLevelIndex", highestUnlockedLevel);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay", LoadSceneMode.Single);
    }
}