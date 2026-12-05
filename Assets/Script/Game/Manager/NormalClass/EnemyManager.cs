using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEditor;
using UnityEngine;

public class EnemyManager
{
    private bool isEditEnemyData = false;
    private readonly List<bool> isEditWave = new();

    private int totalWaves = 0;
    private int totalEnemies = 0;
    private readonly int limitEniemes = 1000;

    public void EditEnemyDataGUI(List<WaveData> waveDatas)
    {
        while (isEditWave.Count < waveDatas.Count) isEditWave.Add(false);
        while (isEditWave.Count > waveDatas.Count) isEditWave.RemoveAt(isEditWave.Count - 1);


        isEditEnemyData = EditorGUILayout.BeginToggleGroup("Enemy Data", isEditEnemyData);
        WaveEdit(waveDatas);

        EditorGUI.indentLevel++;
        if (isEditEnemyData)
        {
            for (int i = 0; i < totalWaves; i++)
            {
                WaveGUI(waveDatas[i].enemyData, i);
            }
        }

        EditorGUI.indentLevel--;
        EditorGUILayout.EndToggleGroup();

        EditorGUILayout.Space(20);
    }

    private void WaveEdit(List<WaveData> waveDatas)
    {    
        EditorGUILayout.BeginHorizontal();

        totalEnemies = CountEnemies(waveDatas);
        GUILayout.Label("Total Enemies", EditorStyles.boldLabel, GUILayout.Width(100));
        EditorGUILayout.IntField(totalEnemies, GUILayout.Width(50));

        EditorGUILayout.EndHorizontal();


        EditorGUILayout.BeginHorizontal();

        totalWaves = waveDatas.Count;
        GUILayout.Label("Total Waves", EditorStyles.boldLabel, GUILayout.Width(100));
        
        if (isEditEnemyData && GUILayout.Button("-", GUILayout.Width(25)))
        {
            totalWaves = Mathf.Max(0, totalWaves - 1);
            if (waveDatas.Count > 0) 
            {
                waveDatas.RemoveAt(waveDatas.Count - 1);
                isEditWave.RemoveAt(isEditWave.Count - 1);
            }
        }
        EditorGUILayout.IntField(totalWaves, GUILayout.Width(50));

        if (isEditEnemyData && GUILayout.Button("+", GUILayout.Width(25)))
        {
            waveDatas.Add(new WaveData());
            isEditWave.Add(false);
        }

        EditorGUILayout.EndHorizontal();

        if (totalEnemies > limitEniemes)
        {
            EditorGUILayout.HelpBox("To much Enemies", MessageType.Warning);
        }
    }

    private void WaveGUI(List<EnemyData> enemyDatas, int index)
    {
        EditorGUILayout.Space(1);

        isEditWave[index] = EditorGUILayout.BeginToggleGroup("Wave " + (index + 1).ToString(), isEditWave[index]);
        EditorGUI.indentLevel++;

        if (isEditWave[index])
        {
            foreach (EnemyType enemyType in Enum.GetValues(typeof(EnemyType)))
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.BeginHorizontal();

                int count = enemyDatas[(int)enemyType].ammount;
                count = EditorGUILayout.IntField(enemyType.ToString(), count);
                if (count < 0) count = 0;

                enemyDatas[(int)enemyType].ammount = count;

                EditorGUILayout.EndHorizontal();  
                EditorGUI.indentLevel--;

            }
        }
        EditorGUI.indentLevel--;
        EditorGUILayout.EndToggleGroup();
    }

    private int CountEnemies(List<WaveData> waveDatas)
    {
        int count = 0;
        foreach (WaveData waveData in waveDatas)
        {
            foreach (EnemyData enemyData in waveData.enemyData)
            {
                count += enemyData.ammount;
            }
        }
        return count;
    }
}

