using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using System.Collections;

public class GameLogic : MonoBehaviour
{
    private LevelManager levelManager;
    private HintManager hintManager;
    
    public List<Tile> currentQueue;
    public int destroyPairs;
    
    private bool canClick = true;
    // private bool isDestroy = false;
    public bool useHint = false;

    private void OnEnable()
    {
        DOTween.SetTweensCapacity(500, 50);
        levelManager = GameManager.instance.levelManager;
        currentQueue = new List<Tile>();

        hintManager = new HintManager(this);
        ActionHandler.undoHintAction = hintManager.UndoHint;
        ActionHandler.fillHintAction = hintManager.FillHint;
        ActionHandler.randomHintAction = hintManager.RandomHint;
    }

    private void OnDisable()
    {
        ActionHandler.undoHintAction = null;
        ActionHandler.fillHintAction = null;
        ActionHandler.randomHintAction = null;
    }

    private void Update()
    {
        if (!GameManager.instance.isPausing) ChooseTile();
    }

    private void ChooseTile()
    {
        // || isDestroy
        if (!Input.GetMouseButtonDown(0) || !canClick  || useHint) return;

        Vector3 position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Tile chosenTile = GetTopTileAtPosition(position);

        if (chosenTile != null)
        {
            SetUpMove(chosenTile);
            AddNewTileToQueue(chosenTile);
        }
    }

    private Tile GetTopTileAtPosition(Vector3 position)
    {
        Collider2D[] colliders = Physics2D.OverlapPointAll(position);
        Tile topTile = null;

        foreach (var collider in colliders)
        {
            Tile tile = collider.GetComponent<Tile>();
            if (topTile == null || (tile.spr.sortingOrder > topTile.spr.sortingOrder))
                topTile = tile;
        }

        return topTile;
    }

    public void AddNewTileToQueue(Tile tile)
    {
        StartCoroutine(HandleTileAddition(tile));
        StartCoroutine(GameManager.instance.CheckWin());
    }

    public void SetUpMove(Tile tile)
    {
        levelManager.levelData.cardDatas[(int)tile.cardType].ammount--;
        levelManager.tiles.Remove(tile);

        tile.isDone = true;
        tile.myCollider.enabled = false;
        tile.spr.sortingOrder = 10000;
        tile.cardImage.sortingOrder = 10001;

        levelManager.layerManager.UpdateLayerTiles(levelManager.tiles);
    }

    private IEnumerator HandleTileAddition(Tile tile)
    {
        canClick = false;
        MainPlayPanel.StopHint?.Invoke();
        AudioManager.OnPlaySFX?.Invoke(AudioType.PickTile);
        if (tile == null)
        {
            Debug.LogError("Tile is null!");
            yield break;
        }

        int posIndex = FindPosCard(tile.cardType);
        currentQueue.Insert(posIndex, tile);
        AnimationTile.MoveToQueue(tile, posIndex);
        
        yield return new WaitForSeconds(0.15f);

        int countCardType = CountCardType(tile.cardType);
        if (countCardType >= 3 && countCardType % 3 == 0) destroyPairs++;
        if (currentQueue.Count - destroyPairs * 3 >= 7) StartCoroutine(GameManager.instance.CheckLose());

        AnimationTile.MoveOthers(currentQueue, 0, 0.2f);
        canClick = true;

        yield return new WaitForSeconds(0.41f);
        if (countCardType == 3 && countCardType % 3 == 0)
        {
            yield return DestroyMatchingTiles(tile.cardType);
        }
    }

    private IEnumerator DestroyMatchingTiles(CardType cardType)
    {
        // isDestroy = true;
        List<Tile> removeTiles = new();
        Sequence sequence = DOTween.Sequence();

        foreach (var tile in currentQueue)
        {
            if (removeTiles.Count >= 3) break;
            if (tile.cardType == cardType)
            {
                Destroy(tile.myCollider);
                tile.isDone = false;
                removeTiles.Add(tile);
            }
        }

        Vector2 pos = removeTiles[0].transform.position + new Vector3(0f, 0.8f);
        string type = removeTiles[0].cardType.ToString();

        AudioManager.OnPlaySFX?.Invoke(AudioType.MatchingTile);
        foreach (var tempTile in removeTiles)
        {
            sequence.Join(AnimationTile.Disapear(tempTile).OnStart(() =>
            {
                tempTile.transform.DOKill();
                currentQueue.Remove(tempTile);
                Destroy(tempTile.gameObject, 1f);
            }));
        }

        yield return new WaitForSeconds(0.2f);
        AnimationTile.MoveOthers(currentQueue, 0, 0.2f);



        // isDestroy = false;
        destroyPairs--;
    }

    private int FindPosCard(CardType cardType)
    {
        for (int i = currentQueue.Count - 1; i >= 0; i--)
        {
            if (currentQueue[i].cardType == cardType) return i + 1;
        }
        return currentQueue.Count;
    }

    public int CountCardType(CardType cardType)
    {
        int count = 0;
        foreach (var tile in currentQueue)
        {
            if (tile.cardType == cardType && tile.isDone) count++;
        }
        return count;
    }
}
