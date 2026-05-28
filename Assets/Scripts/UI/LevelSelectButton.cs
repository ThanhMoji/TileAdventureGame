using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] private int levelIndex;

    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
    }

    private void Start()
    {
        int highestUnlocked = PlayerPrefs.GetInt("HighestUnlockedLevel", 0);
        button.interactable = levelIndex <= highestUnlocked;
    }

    public void SelectLevel()
    {
        if (!button.interactable)
            return;

        PlayerPrefs.SetInt("CurrentLevelIndex", levelIndex);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene("Gameplay", LoadSceneMode.Single);
    }
}