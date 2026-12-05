using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class SettingsPanel : BasePanel
{
    [SerializeField] private Button close;

    private void OnEnable()
    {
        close.onClick.AddListener(() => 
        {
            AudioManager.OnPlaySFX?.Invoke(AudioType.Close);
            uiManager.TurnOffPopUp();
        });


    }

    private void OnDisable()
    {
        close.onClick.RemoveAllListeners();
    }
}
