using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TileAssetDatabase tileAssets;
    [SerializeField] private TileView tilePrefab;
    [SerializeField] private RectTransform boardRoot;
    [SerializeField] private RackManager rackManager;
    [SerializeField] private GameUIManager gameUIManager;

    [Header("Board Settings")]
    [SerializeField] private int tilesPerLayer = 12;
    [SerializeField] private int layerCount = 3;
    [SerializeField] private LevelData currentLevel;

    private readonly List<TileInstance> _tiles = new();
    private int _nextTileId = 1;

    private void Start()
    {
        GenerateBoard();
    }

    private void GenerateBoard()
    {
        ClearBoard();

        LevelData levelToLoad = currentLevel;

        if (LevelManager.Instance != null)
        {
            levelToLoad = LevelManager.Instance.CurrentLevel;
        }

        if (levelToLoad == null)
        {
            Debug.LogError("Level data is missing!");
            return;
        }

        foreach (TileSpawnData spawnData in levelToLoad.tiles)
        {
            var model = new TileModel(
                _nextTileId++,
                spawnData.iconId,
                spawnData.layer
            );

            TileView view = Instantiate(tilePrefab, boardRoot);
            view.name = $"Tile_{model.Id}_L{spawnData.layer}";

            view.SetIcon(tileAssets.GetIcon(spawnData.iconId));

            RectTransform rect = view.GetComponent<RectTransform>();
            rect.anchoredPosition = spawnData.position;

            var tileInstance = new TileInstance(model, view);
            _tiles.Add(tileInstance);
        }

        UpdateBlockedState();
    }

    private void ClearBoard()
    {
        foreach (var tile in _tiles)
        {
            if (tile.View != null)
                Destroy(tile.View.gameObject);
        }

        _tiles.Clear();
    }
    private bool IsOverlapping(RectTransform bottom, RectTransform top)
    {
        Vector2 bottomPos = bottom.anchoredPosition;
        Vector2 topPos = top.anchoredPosition;

        float bottomWidth = bottom.rect.width;
        float bottomHeight = bottom.rect.height;

        float topWidth = top.rect.width;
        float topHeight = top.rect.height;

        float deltaX = Mathf.Abs(bottomPos.x - topPos.x);
        float deltaY = Mathf.Abs(bottomPos.y - topPos.y);

        bool overlapX = deltaX < (bottomWidth + topWidth) / 2f;
        bool overlapY = deltaY < (bottomHeight + topHeight) / 2f;

        return overlapX && overlapY;
    }

    private void UpdateBlockedState()
    {
        foreach (var tile in _tiles)
        {
            if (tile.View == null)
                continue;

            bool blocked = false;

            foreach (var other in _tiles)
            {
                if (other.View == null)
                    continue;

                if (other.Model.Layer <= tile.Model.Layer)
                    continue;

                if (IsOverlapping(tile.RectTransform, other.RectTransform))
                {
                    blocked = true;
                    break;
                }
            }

            tile.View.SetBlocked(blocked);
        }
    }
    private void OnEnable()
    {
        TileInputHandler.OnTileClicked += HandleTileClicked;

        if (rackManager != null)
            rackManager.OnRackFull += HandleRackFull;
    }

    private void OnDisable()
    {
        TileInputHandler.OnTileClicked -= HandleTileClicked;    

        if (rackManager != null)
            rackManager.OnRackFull -= HandleRackFull;
    }

    private void HandleRackFull()
    {
        gameUIManager.ShowLose();
    }
    private void HandleTileClicked(TileView tileView)
    {
        TileInstance clickedTile = null;

        foreach (var tile in _tiles)
        {
            if (tile.View == tileView)
            {
                clickedTile = tile;
                break;
            }
        }

        if (clickedTile == null)
            return;

        clickedTile.Model.Remove();
        _tiles.Remove(clickedTile);

        tileView.SetBlocked(false);

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayTap();
        }

        rackManager.AddTile(tileView);

        UpdateBlockedState();

        UpdateBlockedState();

        if (_tiles.Count == 0)
        {
            if (LevelManager.Instance != null)
            {
                LevelManager.Instance.UnlockNextLevel();
            }

            gameUIManager.ShowWin();
        }
    }
}