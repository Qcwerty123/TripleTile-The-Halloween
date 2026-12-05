using System;
using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;

public class MapLevel : MonoBehaviour
{
    static public Action<string> play;
    public List<Button> buttonLevels;
    public int totalLevels;

    private void Awake()
    {
        SetUpLevel();
    }

    private void SetUpLevel()
    {
        if (!PlayerPrefs.HasKey("currentLevel"))
        {
            PlayerPrefs.SetInt("currentLevel", 1);
        }
        if (!PlayerPrefs.HasKey("maxLevel"))
        {
            PlayerPrefs.SetInt("maxLevel", 1);
        }
    }

    public void Init(int beginIndex)
    {
        buttonLevels = new List<Button>(transform.GetComponentsInChildren<Button>());
        totalLevels = buttonLevels.Count;

        int maxLevel = PlayerPrefs.GetInt("maxLevel");

        for (int i = 0; i < totalLevels; i++)
        {
            Button btn = buttonLevels[i];
            LevelButton lv = btn.GetComponent<LevelButton>();

            lv.Init(beginIndex + i);
            if (lv.levelIndex <= maxLevel)
            {
                lv.OpenLevel(true);
                if (lv.isUnlocked)
                {
                    btn.onClick.AddListener(() => 
                    {
                        PlayerPrefs.SetFloat("currentLevel", lv.levelIndex);

                        play?.Invoke("MainPlay");
                        btn.onClick.RemoveAllListeners();
                        AudioManager.OnPlaySFX?.Invoke(AudioType.Play);
                    });
                }
            }
            else lv.OpenLevel(false);
        }

    }

    private void OnDestroy()
    {
        foreach (Button button in buttonLevels)
        {
            button.onClick.RemoveAllListeners();
        }
    }
}
