using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class WinPanel : BasePanel
{
    [SerializeField] private Button menu;
    [SerializeField] private Button next;
    [SerializeField] private Button retry;

    private void OnEnable()
    {
        menu.onClick.AddListener(() => 
        {
            uiManager.DoLoadScene("MainMenu");
            AudioManager.OnPlaySFX?.Invoke(AudioType.Exit);
        });
        next.onClick.AddListener(() => 
        {
            StartCoroutine(ComingSoon());
            AudioManager.OnPlaySFX?.Invoke(AudioType.Play);
        });
        retry.onClick.AddListener(() => 
        {
            PlayerPrefs.SetInt("currentLevel", PlayerPrefs.GetInt("currentLevel") - 1);
            uiManager.DoLoadScene("MainPlay");
            AudioManager.OnPlaySFX?.Invoke(AudioType.Play);
        });

        ShowVictoryUI();
    }

    private void OnDisable()
    {
        menu.onClick.RemoveAllListeners();
        next.onClick.RemoveAllListeners();
        retry.onClick.RemoveAllListeners();

        KillTweens();
    }

    private IEnumerator ComingSoon()
    {
        int currentLevel = PlayerPrefs.GetInt("currentLevel");
        int maxLevel = PlayerPrefs.GetInt("maxLevel");

        if (currentLevel == maxLevel)
        {
            transform.DOScale(0, 0.5f);
            yield return new WaitForSeconds(0.5f);
            uiManager.TurnOnPopUp("EndPanel", true);
            yield return new WaitForSeconds(3f);
            uiManager.DoLoadScene("MainMenu");
        }
        else uiManager.DoLoadScene("MainPlay");
    }

// }
// using UnityEngine;
// using UnityEngine.UI;
// using DG.Tweening;

// public class VictoryPanelAnimation : MonoBehaviour
// {
    [Header("UI Elements")]
    [SerializeField] private CanvasGroup overlayBackground;
    [SerializeField] private RectTransform victoryBanner;
    [SerializeField] private RectTransform nextLevelButton;
    [SerializeField] private RectTransform[] subButtons; // Home & Restart buttons

    [Header("Animation Settings")]
    [SerializeField] private float animDuration = 0.35f;

    private Sequence showSequence;
    private Tween pulseTween;

    // private void OnEnable()
    // {
    //     ShowVictoryUI();
    // }

    public void ShowVictoryUI()
    {
        AudioManager.OnPlayMusic?.Invoke(AudioType.Win);
        // Stop các tween cũ nếu có
        KillTweens();

        // 1. Reset trạng thái ban đầu (Ẩn hoàn toàn)
        if (overlayBackground != null) overlayBackground.alpha = 0f;
        if (victoryBanner != null) victoryBanner.localScale = Vector3.zero;
        if (nextLevelButton != null) nextLevelButton.localScale = Vector3.zero;

        foreach (var btn in subButtons)
        {
            if (btn != null) btn.localScale = Vector3.zero;
        }

        // 2. Tạo Sequence xuất hiện theo thứ tự của Triple Tile
        showSequence = DOTween.Sequence();

        // Bước A: Fade in nền tối
        if (overlayBackground != null)
        {
            showSequence.Append(overlayBackground.DOFade(1f, 0.2f));
        }

        // Bước B: Banner VICTORY nẩy ra (Ease.OutBack)
        if (victoryBanner != null)
        {
            showSequence.Append(
                victoryBanner.DOScale(Vector3.one, animDuration)
                    .SetEase(Ease.OutBack, 1.4f) // 1.4f tăng độ nẩy nhe
            );
        }

        // Bước C: Nút Next Level nẩy ra ngay sau banner
        if (nextLevelButton != null)
        {
            showSequence.Append(
                nextLevelButton.DOScale(Vector3.one, animDuration * 0.85f)
                    .SetEase(Ease.OutBack, 1.2f)
            );
        }

        // Bước D: Các nút phụ (Home, Restart) đồng thời xuất hiện đuổi theo
        for (int i = 0; i < subButtons.Length; i++)
        {
            if (subButtons[i] == null) continue;
            int index = i;
            showSequence.Join(
                subButtons[index].DOScale(Vector3.one, 0.25f)
                    .SetEase(Ease.OutBack)
                    .SetDelay(0.05f * index) // Stagger từng nút
            );
        }

        // Bước E: Kích hoạt idle pulse cho nút Next Level khi popup hiện xong
        showSequence.OnComplete(StartNextLevelPulse);
    }

    private void StartNextLevelPulse()
    {
        if (nextLevelButton == null) return;

        // Phóng to nhẹ 5% liên tục để kích thích người chơi bấm
        pulseTween = nextLevelButton.DOScale(new Vector3(1.05f, 1.05f, 1f), 0.75f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private void KillTweens()
    {
        showSequence?.Kill();
        pulseTween?.Kill();
    }

    // private void OnDisable()
    // {
    //     KillTweens();
    // }
}