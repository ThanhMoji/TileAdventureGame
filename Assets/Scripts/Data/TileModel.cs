public class TileModel
{
    public int Id { get; }
    public int IconId { get; }
    public int Layer { get; }

    public bool IsRemoved { get; private set; }

    public bool IsActive => !IsRemoved;

    public TileModel(int id, int iconId, int layer)
    {
        Id = id;
        IconId = iconId;
        Layer = layer;
    }

    public void Remove()
    {
        IsRemoved = true;
    }
}