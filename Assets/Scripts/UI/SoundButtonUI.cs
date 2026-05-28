using UnityEngine;
using UnityEngine.UI;

public class SoundButtonUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;

    [SerializeField] private Sprite soundOnSprite;
    [SerializeField] private Sprite soundOffSprite;

    private void Start()
    {
        RefreshIcon();
    }

    public void ToggleSound()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.ToggleMute();
        }

        RefreshIcon();
    }

    private void RefreshIcon()
    {
        bool muted = PlayerPrefs.GetInt("AudioMuted", 0) == 1;

        iconImage.sprite = muted
            ? soundOffSprite
            : soundOnSprite;
    }
}