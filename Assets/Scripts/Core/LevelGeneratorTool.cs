using UnityEngine;

public class LevelGeneratorTool : MonoBehaviour
{
    [SerializeField] private LevelData targetLevel;
    [SerializeField] private int layoutType = 0;

    [ContextMenu("Generate Random Level")]
    private void GenerateLevel()
    {
        targetLevel.tiles.Clear();

        int totalTiles = 36;
        int[] iconPool = GeneratePool(totalTiles);
        int iconIndex = 0;

        for (int i = 0; i < totalTiles; i++)
        {
            Vector2 pos = GetPosition(i, layoutType);
            int layer = GetLayer(i);

            TileSpawnData data = new TileSpawnData();
            data.iconId = iconPool[iconIndex++];
            data.position = pos;
            data.layer = layer;

            targetLevel.tiles.Add(data);
        }
        CenterLevel();

        #if UNITY_EDITOR
                UnityEditor.EditorUtility.SetDirty(targetLevel);
                UnityEditor.AssetDatabase.SaveAssets();
                UnityEditor.AssetDatabase.Refresh();
        #endif

        Debug.Log("Generated " + targetLevel.name + " with layout " + layoutType);
    }

    private Vector2 GetPosition(int index, int type)
    {
        switch (type)
        {
            case 0:
                return GridLayout(index);

            case 1:
                return PyramidLayout(index);

            case 2:
                return XLayout(index);

            case 3:
                return TwoBlocksLayout(index);

            case 4:
                return WideBridgeLayout(index);

            default:
                return GridLayout(index);
        }
    }

    private int GetLayer(int index)
    {
        if (index < 12) return 0;
        if (index < 24) return 1;
        return 2;
    }
    private Vector2 GetLayerOffset(int layer)
    {
        return new Vector2(layer * 60f, -layer * 60f);
    }

    private Vector2 GridLayout(int i)
    {
        int layer = GetLayer(i);
        int local = i % 12;

        int row = local / 4;
        int col = local % 4;

        return new Vector2(
            col * 125,
            -row * 125
        ) + GetLayerOffset(layer);
    }

    private Vector2 PyramidLayout(int i)
    {
        int layer = GetLayer(i);
        int local = i % 12;

        int[] rowCounts = { 5, 4, 3 };
        int row = 0;
        int temp = local;

        while (temp >= rowCounts[row])
        {
            temp -= rowCounts[row];
            row++;
        }

        int col = temp;

        float rowWidth = rowCounts[row] * 140;
        float x = col * 140 - rowWidth / 2f + 70;
        float y = -row * 135;

        return new Vector2(
                x,
                y
        ) + GetLayerOffset(layer);
    }

    private Vector2 XLayout(int i)
    {
        int layer = GetLayer(i);
        int local = i % 12;

        Vector2[] points =
        {
            new Vector2(-300, 250),
            new Vector2(-180, 130),
            new Vector2(-60, 10),
            new Vector2(60, -110),
            new Vector2(180, -230),
            new Vector2(300, -350),

            new Vector2(300, 250),
            new Vector2(180, 130),
            new Vector2(60, 10),
            new Vector2(-60, -110),
            new Vector2(-180, -230),
            new Vector2(-300, -350),
        };

        return points[local] + GetLayerOffset(layer);
    }

    private Vector2 TwoBlocksLayout(int i)
    {
        int layer = GetLayer(i);
        int local = i % 12;

        int block = local < 6 ? 0 : 1;
        int inner = local % 6;

        int row = inner / 3;
        int col = inner % 3;

        float startX = block == 0 ? -330 : 120;

        return new Vector2(
            startX + col * 140,
            120 - row * 140
        ) + GetLayerOffset(layer);
    }

    private Vector2 WideBridgeLayout(int i)
    {
        int layer = GetLayer(i);
        int local = i % 12;

        Vector2[] points =
        {
            new Vector2(-420, 180),
            new Vector2(-280, 180),
            new Vector2(-140, 180),
            new Vector2(0, 180),
            new Vector2(140, 180),
            new Vector2(280, 180),

            new Vector2(-280, 40),
            new Vector2(-140, 40),
            new Vector2(0, 40),
            new Vector2(140, 40),

            new Vector2(-70, -100),
            new Vector2(70, -100),
        };

        return points[local] + GetLayerOffset(layer);
    }

    private int[] GeneratePool(int totalTiles)
    {
        int[] result = new int[totalTiles];
        int index = 0;

        for (int i = 0; i < totalTiles / 3; i++)
        {
            int icon = Random.Range(1, 15);

            result[index++] = icon;
            result[index++] = icon;
            result[index++] = icon;
        }

        for (int i = 0; i < result.Length; i++)
        {
            int rand = Random.Range(i, result.Length);
            (result[i], result[rand]) = (result[rand], result[i]);
        }

        return result;
    }
    private void CenterLevel()
    {
        if (targetLevel.tiles.Count == 0)
            return;

        Vector2 center = Vector2.zero;

        foreach (var tile in targetLevel.tiles)
        {
            center += tile.position;
        }

        center /= targetLevel.tiles.Count;

        for (int i = 0; i < targetLevel.tiles.Count; i++)
        {
            targetLevel.tiles[i].position -= center;
            targetLevel.tiles[i].position += new Vector2(0, 120);
        }
    }
}