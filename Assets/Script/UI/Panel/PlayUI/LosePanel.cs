// using System.Collections;
// using DG.Tweening;
// using TMPro;
// using UnityEngine;
// using UnityEngine.UI;

// public class LosePanel : BasePanel
// {
//     [SerializeField] private TextMeshProUGUI time;
//     [SerializeField] private Slider slider;

//     [SerializeField] private Button menu;
//     [SerializeField] private Button replay;
//     [SerializeField] private Button revive;

//     private void OnEnable()
//     {
//         menu.onClick.AddListener(() => 
//         {
//             uiManager.DoLoadScene("MainMenu");
//             AudioManager.OnPlaySFX?.Invoke(AudioType.Exit);
//         });
//         replay.onClick.AddListener(() => 
//         {
//             uiManager.DoLoadScene("MainPlay");
//             AudioManager.OnPlaySFX?.Invoke(AudioType.Play);
//         });
//         revive.onClick.AddListener(() => 
//         {
//             StartCoroutine(WatchAdsRevive());
//             AudioManager.OnPlaySFX?.Invoke(AudioType.Close);
//         });

//         StartCoroutine(CountDown());
//     }


//     private IEnumerator CountDown()
//     {
//         slider.maxValue = 11;
//         slider.value = 11;
//         slider.DOValue(0, slider.maxValue).SetEase(Ease.OutQuad).OnComplete(() => slider.transform.parent.gameObject.SetActive(false));
//         float t = 10;
//         while (t >= 0)
//         {
//             time.text = t.ToString() + " s";
//             yield return new WaitForSeconds(1f);
//             t--;
//         }
//     }

//     private IEnumerator WatchAdsRevive()
//     {
//         slider.DOKill();
//         uiManager.TurnOffPopUp();
//         yield return new WaitForSeconds(0.49f);
//         ActionHandler.undoHintAction?.Invoke();
//     }
// }
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LosePanel : BasePanel
{
    [Header("UI Components")]
    [SerializeField] private RectTransform titleTransform; // Chữ "TRY AGAIN!" (nếu có)
    [SerializeField] private TextMeshProUGUI time;
    [SerializeField] private Slider slider;

    [SerializeField] private Button menu;
    [SerializeField] private Button replay;
    [SerializeField] private Button revive;

    [Header("Animation Settings")]
    [SerializeField] private float animDuration = 0.35f;

    private Sequence showSequence;
    private Tween pulseTween;
    private Tween sliderTween;
    private Coroutine countdownCoroutine;

    private void Awake()
    {
        // Gán listener 1 lần duy nhất trong Awake để tránh trùng lặp khi OnEnable kích hoạt nhiều lần
        menu.onClick.AddListener(OnMenuClicked);
        replay.onClick.AddListener(OnReplayClicked);
        revive.onClick.AddListener(OnReviveClicked);
    }

    private void OnEnable()
    {
        PlayShowAnimation();
    }

    private void PlayShowAnimation()
    {
        AudioManager.OnPlayMusic?.Invoke(AudioType.Lose);
        KillAllTweens();

        // 1. Reset scale về 0 trước khi chạy animation
        if (titleTransform != null) titleTransform.localScale = Vector3.zero;
        if (slider != null) slider.transform.localScale = Vector3.zero;
        if (revive != null) revive.transform.localScale = Vector3.zero;
        if (menu != null) menu.transform.localScale = Vector3.zero;
        if (replay != null) replay.transform.localScale = Vector3.zero;

        showSequence = DOTween.Sequence();

        // 2. Chạy Sequence xuất hiện nẩy kiểu OutBack
        if (titleTransform != null)
        {
            showSequence.Append(titleTransform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack, 1.3f));
        }

        if (slider != null)
        {
            showSequence.Join(slider.transform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack));
        }

        if (revive != null)
        {
            showSequence.Append(revive.transform.DOScale(Vector3.one, animDuration).SetEase(Ease.OutBack, 1.4f));
        }

        if (menu != null)
        {
            showSequence.Join(menu.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBack).SetDelay(0.05f));
        }

        if (replay != null)
        {
            showSequence.Join(replay.transform.DOScale(Vector3.one, 0.25f).SetEase(Ease.OutBack).SetDelay(0.1f));
        }

        // 3. Khi hiện xong UI mới bắt đầu đếm ngược và chạy nhịp thở cho nút Revive
        showSequence.OnComplete(() =>
        {
            StartRevivePulse();
            countdownCoroutine = StartCoroutine(CountDown());
        });
    }

    private void StartRevivePulse()
    {
        if (revive == null) return;

        // Phóng to nhẹ 6% lặp lại vô hạn để kích thích bấm
        pulseTween = revive.transform.DOScale(new Vector3(1.06f, 1.06f, 1f), 0.65f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo);
    }

    private IEnumerator CountDown()
    {
        if (slider == null) yield break;

        slider.maxValue = 11;
        slider.value = 11;

        sliderTween = slider.DOValue(0, slider.maxValue)
            .SetEase(Ease.OutQuad)
            .OnComplete(() =>
            {
                if (slider.transform.parent != null)
                    slider.transform.parent.gameObject.SetActive(false);
            });

        float t = 10;
        while (t >= 0)
        {
            if (time != null) time.text = $"{t} s";
            yield return new WaitForSeconds(1f);
            t--;
        }
    }

    private void OnMenuClicked()
    {
        uiManager.DoLoadScene("MainMenu");
        AudioManager.OnPlaySFX?.Invoke(AudioType.Exit);
    }

    private void OnReplayClicked()
    {
        uiManager.DoLoadScene("MainPlay");
        AudioManager.OnPlaySFX?.Invoke(AudioType.Play);
    }

    private void OnReviveClicked()
    {
        StartCoroutine(WatchAdsRevive());
        AudioManager.OnPlaySFX?.Invoke(AudioType.Close);
    }

    private IEnumerator WatchAdsRevive()
    {
        KillAllTweens();
        uiManager.TurnOffPopUp();
        yield return new WaitForSeconds(0.49f);
        AudioManager.OnPlayMusic?.Invoke(AudioType.BackgroundPlay);
        ActionHandler.undoHintAction?.Invoke();
    }

    private void KillAllTweens()
    {
        showSequence?.Kill();
        pulseTween?.Kill();
        sliderTween?.Kill();

        if (countdownCoroutine != null)
        {
            StopCoroutine(countdownCoroutine);
            countdownCoroutine = null;
        }
    }

    private void OnDisable()
    {
        KillAllTweens();
    }
}