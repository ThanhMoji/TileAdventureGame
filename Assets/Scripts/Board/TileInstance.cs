using UnityEngine;

public class TileInstance
{
    public TileModel Model { get; }
    public TileView View { get; }
    public RectTransform RectTransform { get; }

    public TileInstance(TileModel model, TileView view)
    {
        Model = model;
        View = view;
        RectTransform = view.GetComponent<RectTransform>();
    }
}