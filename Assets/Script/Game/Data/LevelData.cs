using System;
using System.Collections.Generic;

[Serializable]
public class LevelData
{
    public List<TileData> tileDatas;
    public List<CardData> cardDatas;
    public List<WaveData> waveDatas;

    public LevelData ()
    {
        tileDatas = new List<TileData>();
        cardDatas = CardData.InitCardDatas();
        waveDatas = new();
    }
}


