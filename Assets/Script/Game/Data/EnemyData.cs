using System;
using System.Collections.Generic;

public enum EnemyType
{
    Normal,
    Hard,
    Boss
}

[Serializable]
public class EnemyData
{
    public EnemyType enemyType;
    public int ammount;

    public EnemyData()
    {
        ammount = 0;
    }

    public static List<EnemyData> InitEnemyDatas()
    {
        List<EnemyData> newEnemyDatas = new();

        for (int i = 0; i < Enum.GetValues(typeof(EnemyType)).Length; i++)
        {
            newEnemyDatas.Add(new EnemyData());
        }

        return newEnemyDatas;  
    }
}

[Serializable]
public class WaveData
{
    public List<EnemyData> enemyData;

    public WaveData()
    {
        enemyData = EnemyData.InitEnemyDatas();
    }

    public static List<WaveData> UpdateNewEnemyType(List<WaveData> waveDatas)
    {
        List<WaveData> newWaveDatas = new();

        for (int i = 0; i < waveDatas.Count; i++)
        {
            WaveData newWaveData = new();

            foreach (EnemyType enemyType in Enum.GetValues(typeof(EnemyType)))
            {
                int index = (int)enemyType;
                if (index < waveDatas[i].enemyData.Count)
                {
                    newWaveData.enemyData[index] = waveDatas[i].enemyData[index];
                }
            }

            newWaveDatas.Add(newWaveData);
        }
        
        return newWaveDatas;
    }
}
