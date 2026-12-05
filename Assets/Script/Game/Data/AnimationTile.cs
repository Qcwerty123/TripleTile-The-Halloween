using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.WSA;

public class AnimationTile : MonoBehaviour
{
    private static Vector3 targetPos;
    private static Vector3 offsetPos;
    public void OnEnable()
    {
        targetPos = new Vector3(-2.4f, -4.5f, 0f);
        offsetPos = new Vector3(0.8f, 0f, 0f);
    }

    public static void MoveToQueue(Tile tile, int posIndex)
    {
        tile.transform.DOScale(tile.transform.localScale * 1.5f, 0.1f)
        .OnComplete(() => {
            tile.transform.DOMove(targetPos + posIndex * offsetPos, 0.3f)
            .SetEase(Ease.InOutQuad)
            .OnStart(() => 
            {
                tile.transform.DOScale(new Vector3(0.7f, 0.8f, 1f), 0.3f);
                tile.transform.DORotate(new Vector3(0, 60, 0), 0.1f, RotateMode.FastBeyond360).OnComplete(() =>
                {
                    tile.transform.DORotate(new Vector3(0, 0, 0), 0.2f, RotateMode.FastBeyond360);
                });
            })
            .OnComplete(() =>
            {
                tile.spr.sortingOrder = tile.startOrder;
                tile.cardImage.sortingOrder = tile.startOrder + 1;

                tile.transform.DORotate(new Vector3(0, 0, 15), 0.05f, RotateMode.LocalAxisAdd)
                .SetEase(Ease.InOutSine)
                .SetLoops(3, LoopType.Yoyo).OnComplete(() => 
                {
                    tile.transform.eulerAngles = Vector3.zero;
                });
            });
        });
    }

    public static void MoveOthers(List<Tile> currentQueue, int index, float duration)
    {
        for (int i = index; i < currentQueue.Count; i++)
        {
            Tile tempTile = currentQueue[i];
            Vector3 target = targetPos +  i * offsetPos;
            if (tempTile.transform.position == target) continue;
            tempTile.transform.DOMove(target, duration, false).SetEase(Ease.InSine);
        }
        
    }

    public static Tween Disapear(Tile tile)
    {
        return tile.transform.DOScale(new Vector3(0, 0, 0), 0.25f);
    } 
}
