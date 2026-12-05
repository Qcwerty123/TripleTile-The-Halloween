using UnityEngine;
using UnityEngine.UI;

public class PausePanel : BasePanel
{
    [SerializeField] private Button menu;
    [SerializeField] private Button _continue;
    [SerializeField] private Button replay;

    private void OnEnable()
    {
        menu.onClick.AddListener(() => 
        {
            uiManager.DoLoadScene("MainMenu");
            AudioManager.OnPlaySFX?.Invoke(AudioType.Exit);
        });
        _continue.onClick.AddListener(() => 
        {
            uiManager.TurnOffPopUp();
            AudioManager.OnPlaySFX?.Invoke(AudioType.Close);
        });
        replay.onClick.AddListener(() => 
        {
            uiManager.DoLoadScene("MainPlay");
            AudioManager.OnPlaySFX?.Invoke(AudioType.Play);
        });
    }

    private void OnDisable()
    {
        menu.onClick.RemoveAllListeners();
        _continue.onClick.RemoveAllListeners();
        replay.onClick.RemoveAllListeners();
    }

}
