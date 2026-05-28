using UnityEngine;
using UnityEngine.UI;

public class TileView : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private GameObject blockOverlay;

    public bool IsBlocked { get; private set; }

    public Sprite IconSprite => iconImage.sprite;

    public void SetIcon(Sprite sprite)
    {
        iconImage.sprite = sprite;
    }

    public void SetBlocked(bool blocked)
    {
        IsBlocked = blocked;
        blockOverlay.SetActive(blocked);
    }
}