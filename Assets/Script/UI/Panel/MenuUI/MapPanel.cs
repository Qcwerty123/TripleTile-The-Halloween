using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MapPanel : BasePanel
{
    [SerializeField] private Button settings;

    private void OnEnable()
    {
        settings.onClick.AddListener(() => 
        {
            uiManager.TurnOnPopUp("SettingsPanel", true);
            AudioManager.OnPlaySFX?.Invoke(AudioType.NormalButton);
        });
    }

    private void OnDisable()
    {
        settings.onClick.RemoveAllListeners();
    }


}
