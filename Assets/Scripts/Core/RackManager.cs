using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System;


public class RackManager : MonoBehaviour
{
    [SerializeField] private RectTransform rackSlotsRoot;
    [SerializeField] private int maxSlots = 7;

    private readonly List<TileView> _rackTiles = new();

    public bool IsFull => _rackTiles.Count >= maxSlots;

    public event Action OnRackFull;

    public void AddTile(TileView tileView)
    {
        if (IsFull)
        {
            Debug.Log("Rack full!");
            return;
        }

        _rackTiles.Add(tileView);

        tileView.transform.SetParent(rackSlotsRoot, false);
        tileView.transform.localScale = Vector3.zero;

        RectTransform rect = tileView.GetComponent<RectTransform>();
        rect.anchoredPosition = Vector2.zero;

        LayoutElement layoutElement = tileView.GetComponent<LayoutElement>();
        if (layoutElement == null)
            layoutElement = tileView.gameObject.AddComponent<LayoutElement>();

        layoutElement.minWidth = 120;
        layoutElement.minHeight = 120;
        layoutElement.preferredWidth = 120;
        layoutElement.preferredHeight = 120;
        layoutElement.flexibleWidth = 0;
        layoutElement.flexibleHeight = 0;

        SortRack();

        tileView.transform
            .DOScale(Vector3.one, 0.25f)
            .SetEase(Ease.OutBack)
            .OnComplete(() =>
            {
                CheckMatch();

                if (IsFull)
                {
                    OnRackFull?.Invoke();
                }
            });
    }

    private void SortRack()
    {
        _rackTiles.Sort((a, b) =>
        {
            return string.Compare(a.IconSprite.name, b.IconSprite.name);
        });

        for (int i = 0; i < _rackTiles.Count; i++)
        {
            _rackTiles[i].transform.SetSiblingIndex(i);
        }
    }

    private void CheckMatch()
    {
        Dictionary<Sprite, List<TileView>> groups = new();


        foreach (var tile in _rackTiles)
        {
            Sprite icon = tile.IconSprite;

            if (!groups.ContainsKey(icon))
                groups[icon] = new List<TileView>();

            groups[icon].Add(tile);
        }

        foreach (var pair in groups)
        {
            if (pair.Value.Count >= 3)
            {
                List<TileView> matchedTiles = pair.Value.GetRange(0, 3);

                if (AudioManager.Instance != null)
                {
                    AudioManager.Instance.PlayMatch();
                }

                foreach (var tile in matchedTiles)
                {
                    _rackTiles.Remove(tile);

                    tile.transform.DOKill();

                    tile.transform
                        .DOScale(Vector3.zero, 0.2f)
                        .SetEase(Ease.InBack)
                        .OnComplete(() =>
                        {
                            if (tile != null)
                            {
                                tile.transform.DOKill();
                                Destroy(tile.gameObject);
                            }
                        });
                }

                SortRack();
                break;
            }
        }
    }
    private void OnDestroy()
    {
        foreach (var tile in _rackTiles)
        {
            if (tile != null)
                tile.transform.DOKill();
        }
    }
}