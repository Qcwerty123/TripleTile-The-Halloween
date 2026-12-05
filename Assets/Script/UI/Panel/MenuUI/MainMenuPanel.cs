using UnityEngine;
using UnityEngine.UI;

public class MainMenuPanel : BasePanel
{
    [SerializeField] private Button play;
    private void OnEnable()
    {
        play.onClick.AddListener(() => 
        {
            uiManager.DoLoadPanel("MapPanel");
            AudioManager.OnPlaySFX?.Invoke(AudioType.NormalButton);
        });
    }

    private void OnDisable()
    {
        play.onClick.RemoveAllListeners();
    }
}
