using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainPlayPanel : BasePanel
{
    [SerializeField] private GameObject stopPanel;

    [SerializeField] private TextMeshProUGUI currentLevelText;
    
    [SerializeField] private Button pause;
    
    [SerializeField] private Button undo;
    [SerializeField] private Button fill;
    [SerializeField] private Button random;

    public static Action StopHint;


    private void OnEnable()
    {
        pause.onClick.AddListener(() => 
        {
            uiManager.TurnOnPopUp("PausePanel", true);
            AudioManager.OnPlaySFX?.Invoke(AudioType.NormalButton);
        });
        
        undo.onClick.AddListener(() => 
        {
            ActionHandler.undoHintAction?.Invoke();
            AudioManager.OnPlaySFX?.Invoke(AudioType.NormalButton);
        });

        fill.onClick.AddListener(() => 
        {
            ActionHandler.fillHintAction?.Invoke();
            AudioManager.OnPlaySFX?.Invoke(AudioType.NormalButton);
        });

        random.onClick.AddListener(() => 
        {
            ActionHandler.randomHintAction?.Invoke();
            AudioManager.OnPlaySFX?.Invoke(AudioType.NormalButton);
        });

        int currentLevel = PlayerPrefs.GetInt("currentLevel") + 1;
        currentLevelText.text = "LEVEL " + currentLevel;

        StopHint += StopSpawn;
    }

    private void OnDisable()
    {
        pause.onClick.RemoveAllListeners();
        undo.onClick.RemoveAllListeners();
        fill.onClick.RemoveAllListeners();
        random.onClick.RemoveAllListeners();

        StopHint -= StopSpawn;
    }


    private void StopSpawn()
    {
        StartCoroutine(StopSpamHint());
    }

    private IEnumerator StopSpamHint()
    {
        if (!stopPanel.activeSelf)
        {
            stopPanel.SetActive(true);
            yield return new WaitForSeconds(1.25f);
            stopPanel.SetActive(false);
        }
    }
}
