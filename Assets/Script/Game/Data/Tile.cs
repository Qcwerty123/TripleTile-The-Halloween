using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Tile : MonoBehaviour
{
    public Vector3 startPos;
    public Vector3 startScale;
    public int startOrder;

    public Collider2D myCollider;
    public List<Collider2D> startColliders = new List<Collider2D>();
    public List<Collider2D> checkColliders = new List<Collider2D>();

    public SpriteRenderer spr;
    public SpriteRenderer cardImage;

    public CardType cardType;
    public bool isDone = false;

    public void AddCheckCollider()
    {
        Physics2D.SyncTransforms();
        checkColliders = Physics2D.OverlapBoxAll(myCollider.bounds.center, myCollider.bounds.size / 2 + Vector3.forward, 0f).ToList();
        checkColliders.Remove(myCollider);

        startColliders = checkColliders.ToList();
    }

    public bool IsActive()
    { 
        checkColliders.Clear();
        foreach (var collider in startColliders)
        {
            // Tile đã bị xóa
            if (collider == null) continue;
            
            // Tile đang ở trong hàng đợi nếu Undo thì quay lại
            if (!collider.GetComponent<Tile>().isDone) checkColliders.Add(collider);
        }
        if (checkColliders.Count > 0) return false;
        return true;
    }

    public void ChangeColor(float alpha)
    {
        #if UNITY_EDITOR
        spr.color = new Color(alpha, alpha, alpha, 1f);
        cardImage.color = new Color(alpha, alpha, alpha, 1f);
        #endif
        spr.DOColor(new Color(alpha, alpha, alpha, 1f), 0.5f).SetEase(Ease.InOutQuad).OnStart(() =>
        {
            cardImage.DOColor(new Color(alpha, alpha, alpha, 1f), 0.5f).SetEase(Ease.InOutQuad);
        });
        
    }
}
