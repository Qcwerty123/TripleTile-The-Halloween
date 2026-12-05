using System;
using UnityEngine;

[Serializable]
public class TileData
{
    public int sortingOrderSpr; 
    public Vector3 spawnPosition;
    public Vector3 scale;

    public TileData(int sortingOrderSpr, Vector3 spawnPosition)
    {
        this.sortingOrderSpr = sortingOrderSpr;
        this.spawnPosition = spawnPosition;
    }
}
