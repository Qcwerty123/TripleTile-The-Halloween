// using UnityEngine.UI;
// using UnityEngine;
// using DG.Tweening;

// public class LoadScenePanel : BasePanel
// {
//     public void FadeIn()
//     {
//         LoadSceneEffect(0, 0.85f, 1, true);
//     }

//     public void FadeOut()
//     {
//         LoadSceneEffect(0.85f, 0f, 0.5f, false);
//     }

//     private void LoadSceneEffect(float stAlpha, float edAlpha, float duration, bool hold)
//     {
//         transform.DOKill();
//         Image img = transform.GetComponent<Image>();
//         img.color = new Color(0, 0, 0, stAlpha);
//         img.DOKill();
//         img.DOColor(new Color(0, 0, 0, edAlpha), duration)
//             .OnComplete(() =>
//             {
//                 if (!hold) 
//                 {
//                     transform.DOKill();
//                     Destroy(transform.gameObject, duration + 0.1f);
//                 }
//             });
//     }
// }
