using TMPro;
using UnityEngine;

public class LevelUI : MonoBehaviour
{
    [SerializeField] private TMP_Text levelText;

    private void Start()
    {
        int currentLevel = PlayerPrefs.GetInt("CurrentLevelIndex", 0) + 1;

        levelText.text = "LEVEL " + currentLevel;
    }
}