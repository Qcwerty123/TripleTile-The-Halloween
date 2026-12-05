using System;
using System.Collections.Generic;
using System.Diagnostics;

public enum CardType
{
    Tower_Wind,
    Tower_Fire,
    Tower_Electric,
    Buff_Freeze,
    Buff_Meteor,
    Buff_HP_Recovery,
    Buff_Time_Extension,
    Buff_Damage_Boost
}

[Serializable]
public class CardData
{
    public CardType cardType; 
    public bool isUse;
    public int ammount;

    public CardData()
    {
        isUse = false;
        ammount = 0;
    }

    public static int TowerCount()
    {
        int count = 0;

        foreach (string name in Enum.GetNames(typeof(CardType)))
        {
            if (name.Contains("Tower")) count++;
        }

        return count;
    }

    public static List<CardData> InitCardDatas()
    {
        List<CardData> newCardDatas = new();

        for (int i = 0; i < Enum.GetValues(typeof(CardType)).Length; i++)
        {
            newCardDatas.Add(new CardData());
        }
        return newCardDatas;
    }

    public static List<CardData> UpdateNewCardType(List<CardData> cardDatas)
    {
        List<CardData> newCardDatas = InitCardDatas();
        
        foreach (CardType cardType in Enum.GetValues(typeof(CardType)))
        {
            int index = (int)cardType;
            if (index < cardDatas.Count)
            {
                newCardDatas[index] = cardDatas[index];
            }
        }

        return newCardDatas;

    }
}
