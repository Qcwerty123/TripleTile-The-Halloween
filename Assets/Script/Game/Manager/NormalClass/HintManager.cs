using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class HintManager
{
    private readonly GameLogic gameLogic;
    private readonly GameManager gameManager;


    public HintManager(GameLogic gameLogic)
    {
        this.gameLogic = gameLogic;
        gameManager = GameManager.instance;
    }


    public void UndoHint()
    {
        if (gameLogic.currentQueue.Count == 0) return;

        MainPlayPanel.StopHint?.Invoke();
        gameLogic.useHint = true;

        Tile undoTile = gameLogic.currentQueue[^1];
        gameLogic.currentQueue.Remove(undoTile);

        undoTile.spr.sortingOrder = 20000;
        undoTile.spr.DOColor(new Color(1f, 0f, 0.2f, 1), 0.25f);
        undoTile.transform.DOScale(undoTile.transform.localScale * 2, 0.25f)
            .OnComplete(() => ResetTile(undoTile));

        gameManager.tiles.Add(undoTile);
        gameManager.levelManager.levelData.cardDatas[(int)undoTile.cardType].ammount++;
    }

    private void ResetTile(Tile tile)
    {
        tile.transform.DOScale(0, 0.15f).OnComplete(() =>
        {
            tile.transform.position = tile.startPos;
            tile.spr.sortingOrder = tile.startOrder;
            tile.transform.DOScale(tile.startScale, 0.5f);

            tile.myCollider.enabled = true;
            tile.isDone = false;
            gameManager.levelManager.layerManager.UpdateLayerTiles(gameManager.tiles);
            
            gameLogic.useHint = false;
        });
    }


    public void FillHint()
    {
        MainPlayPanel.StopHint?.Invoke();
        gameLogic.useHint = true;

        List<Tile> tiles = gameManager.tiles;
        if (tiles.Count == 0) return;

        CardType fillType = GetFillType(tiles);
        List<Tile> fillTile = FindFillTiles(tiles, fillType);
        gameManager.levelManager.tileManager.SortTile(fillTile);

        AnimateFillHint(fillTile);
    }

    private CardType GetFillType(List<Tile> tiles)
    {
        if (gameLogic.currentQueue.Count == 0)
            return tiles[Random.Range(0, tiles.Count)].cardType;

        int index = Random.Range(0, gameLogic.currentQueue.Count);
        return gameLogic.currentQueue[index].cardType;
    }

    private List<Tile> FindFillTiles(List<Tile> tiles, CardType fillType)
    {
        List<Tile> fillTile = new();
        int count = 3 - gameLogic.CountCardType(fillType);

        foreach (var tile in tiles)
        {
            if (count == 0) break;
            if (tile.cardType == fillType)
            {
                fillTile.Add(tile);
                count--;
            }
        }
        return fillTile;
    }

    private void AnimateFillHint(List<Tile> fillTile)
    {
        Sequence sequence = DOTween.Sequence();

        for (int i = 0; i < fillTile.Count; i++)
        {
            Tile temp = fillTile[i];
            temp.ChangeColor(1);
            gameLogic.SetUpMove(temp);
            
            sequence.Join(
            temp.transform.DOMove(new Vector3((i - 0.5f * (fillTile.Count - 1)) * 1.15f, 0.8f, 0), 0.5f)
                .OnStart(() =>
                {
                    temp.spr.DOColor(new Color(0f, 1f, 1f, 1), 0.5f);
                })

                .OnComplete(() =>
                {   
                    gameLogic.AddNewTileToQueue(temp);
                })
            );
            

        }
        sequence.OnComplete(() => gameLogic.useHint = false);
    }


    public void RandomHint()
    {
        MainPlayPanel.StopHint?.Invoke();
        gameLogic.useHint = true;
        List<Tile> tiles = gameManager.tiles;

        foreach (var tile in tiles)
        {
            tile.transform.DORotate(new Vector3(0, 90, 0), 0.25f).OnComplete(() =>
            {
                tile.transform.localScale *= 0.9f;
                tile.cardImage.gameObject.SetActive(false);
                tile.transform.DORotate(new Vector3(0, 180, 0), 0.25f);
                tile.spr.DOColor(new Color(0f, 1f, 0.5f), 0.25f);
            });
        }

        DOVirtual.DelayedCall(0.75f, () =>
        {
            Sequence sequence = DOTween.Sequence();

            gameManager.levelManager.cardManager.RandomCards(gameManager.levelManager.levelData.cardDatas, tiles);

            foreach (var tile in tiles)
            {
                sequence.Join(tile.transform.DORotate(new Vector3(0, 90, 0), 0.25f).OnComplete(() =>
                {
                    tile.transform.localScale /= 0.9f;
                    tile.cardImage.gameObject.SetActive(true);
                    tile.transform.DORotate(new Vector3(0, 0, 0), 0.25f);
                }));
            }

            sequence.OnComplete(() =>
            {
                gameManager.levelManager.layerManager.UpdateLayerTiles(tiles);
                gameLogic.useHint = false;
            });
            
           
        });
    }
}
