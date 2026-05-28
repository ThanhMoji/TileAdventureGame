using UnityEngine;

public class TileAssetDatabase : MonoBehaviour
{
    [SerializeField] private Sprite[] tileIcons; // size = 14

    public Sprite GetIcon(int iconId)
    {
        int index = iconId - 1;
        if (index < 0 || index >= tileIcons.Length)
            return null;

        return tileIcons[index];
    }
}