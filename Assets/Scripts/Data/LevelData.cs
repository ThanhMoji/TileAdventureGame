using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Game/Level Data")]
public class LevelData : ScriptableObject
{
    public List<TileSpawnData> tiles = new();
}