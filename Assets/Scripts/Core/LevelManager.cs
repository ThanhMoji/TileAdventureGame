using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [SerializeField] private LevelData[] levels;

    private const string CurrentLevelKey = "CurrentLevelIndex";

    public int CurrentLevelIndex
    {
        get => PlayerPrefs.GetInt(CurrentLevelKey, 0);
        private set
        {
            PlayerPrefs.SetInt(CurrentLevelKey, value);
            PlayerPrefs.Save();
        }
    }

    public LevelData CurrentLevel => levels[CurrentLevelIndex];

    private void Awake()
    {
        Instance = this;
    }

    public void SetLevel(int index)
    {
        if (index < 0 || index >= levels.Length)
            index = 0;

        CurrentLevelIndex = index;
    }

    public void GoToNextLevel()
    {
        int nextIndex = CurrentLevelIndex + 1;

        if (nextIndex >= levels.Length)
            nextIndex = 0;

        CurrentLevelIndex = nextIndex;
    }

    public int HighestUnlockedLevel
    {
        get => PlayerPrefs.GetInt("HighestUnlockedLevel", 0);
        private set
        {
            PlayerPrefs.SetInt("HighestUnlockedLevel", value);
            PlayerPrefs.Save();
        }
    }

    public bool IsLevelUnlocked(int index)
    {
        return index <= HighestUnlockedLevel;
    }

    public void UnlockNextLevel()
    {
        int nextIndex = CurrentLevelIndex + 1;

        if (nextIndex > HighestUnlockedLevel && nextIndex < levels.Length)
        {
            HighestUnlockedLevel = nextIndex;
        }
    }
}