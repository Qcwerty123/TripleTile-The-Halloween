using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CardManager
{
    private bool isEditCardData = false;

    private int totalCards = 0;
    private readonly int totalTower;

    private readonly List<Sprite> cardSprites;
    private readonly List<Sprite> tileSprites;
    

    public CardManager()
    {
        cardSprites = new List<Sprite>(Resources.LoadAll<Sprite>("CardSprite"));
        tileSprites = new List<Sprite>(Resources.LoadAll<Sprite>("Tile"));
        totalTower = CardData.TowerCount();
        // Debug.Log("Card Sprites: " + cardSprites.Count);
    }

    public void EditCardDataGUI(List<CardData> cardDatas, List<Tile>tiles)
    {

        EditorGUILayout.BeginHorizontal();

        GetTotalCards(cardDatas);
        GUILayout.Label("Total Cards", EditorStyles.boldLabel, GUILayout.Width(100));
        EditorGUILayout.IntField(totalCards, GUILayout.Width(50));

        EditorGUILayout.EndHorizontal();


        isEditCardData = EditorGUILayout.BeginToggleGroup("Card Data", isEditCardData);
        EditorGUI.indentLevel++;
        

        if (isEditCardData)
        {
            foreach (CardType cardType in Enum.GetValues(typeof(CardType)))
            {
                EditorGUILayout.BeginHorizontal();
                bool use = cardDatas[(int)cardType].isUse;
                use = EditorGUILayout.BeginToggleGroup(cardType.ToString() + " (x3)", use);
                cardDatas[(int)cardType].isUse = use;

                EditorGUILayout.BeginHorizontal();
                GUILayout.FlexibleSpace();
                EditorGUI.indentLevel--;

                int count = cardDatas[(int)cardType].ammount / 3;
                if (GUILayout.Button("-", GUILayout.Width(25)))
                {
                    count = Mathf.Max(0, count - 1);
                }
                count = EditorGUILayout.IntField(count, GUILayout.Width(50));

                if (GUILayout.Button("+", GUILayout.Width(25)))
                {
                    count++;
                }
                cardDatas[(int)cardType].ammount = count * 3;
                

                EditorGUI.indentLevel++;
                EditorGUILayout.EndHorizontal();
                EditorGUILayout.EndToggleGroup();
                EditorGUILayout.EndHorizontal();
                
            }

            EditorGUI.indentLevel--;
            bool check = totalCards != tiles.Count;
            EditorGUI.BeginDisabledGroup(check);
            if (GUILayout.Button("Random Cards"))
            {
                RandomCards(cardDatas, tiles);
            }
            EditorGUI.EndDisabledGroup();

            if (check) EditorGUILayout.HelpBox("Total Cards must match Total Tiles to randomize!", MessageType.Warning);
            EditorGUI.indentLevel++;
        }
        
        EditorGUI.indentLevel--;
        EditorGUILayout.EndToggleGroup();

        EditorGUILayout.Space(20);
    }

    private void GetTotalCards(List<CardData> cardDatas)
    {
        totalCards = 0;
        foreach (CardType cardType in Enum.GetValues(typeof(CardType)))
        {
            if (cardDatas[(int)cardType].isUse)
            {
                totalCards += cardDatas[(int)cardType].ammount;
            }
        }
    }

    public void RandomCards(List<CardData> cardDatas, List<Tile> tiles)
    {
        // tileManager.NormalizeTileGroupPos();
        List<Tile> tempTiles = new();

        foreach (CardType cardType in Enum.GetValues(typeof(CardType)))
        {
            bool use = cardDatas[(int)cardType].isUse;
            if (!use) continue;

            int count = cardDatas[(int)cardType].ammount;
            while (count-- > 0)
            {
                int index = UnityEngine.Random.Range(0, tiles.Count);

                Tile tempTile = tiles[index];

                tempTile.cardType = cardType;
                tempTile.cardImage.sprite = cardSprites[(int)cardType];

                if ((int)tempTile.cardType >= totalTower)
                {
                    tempTile.spr.sprite = tileSprites[0];
                }
                else tempTile.spr.sprite = tileSprites[0];

                tempTiles.Add(tempTile);
                tiles.RemoveAt(index);
            }
        }
        tiles.Clear();
        tiles.AddRange(tempTiles);

    }
}
