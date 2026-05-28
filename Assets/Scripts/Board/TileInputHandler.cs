using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class TileInputHandler : MonoBehaviour, IPointerClickHandler
{
    public static event Action<TileView> OnTileClicked;

    private TileView _tileView;

    private void Awake()
    {
        _tileView = GetComponent<TileView>();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (_tileView.IsBlocked)
            return;

        Debug.Log("Clicked: " + gameObject.name);

        OnTileClicked?.Invoke(_tileView);
    }
}