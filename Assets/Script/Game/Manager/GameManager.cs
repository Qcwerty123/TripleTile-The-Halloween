using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    // public PlayerData playerData;
    public LevelManager levelManager;
    public List<Tile> tiles;

    public bool isPausing;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        levelManager = new LevelManager();
        StartCoroutine(Loading());
        isPausing = true;
    }

    private IEnumerator Loading()
    {
        yield return new WaitForSeconds(0.25f);
        int currentLevel = PlayerPrefs.GetInt("currentLevel");

        levelManager.LoadLevel(JsonHandler.myLevels[currentLevel], transform);
        levelManager.tileManager.NormalizeTileGroupPos(levelManager.tiles);
        tiles = levelManager.tiles;
        StartCoroutine(MoveDown());
    }

    private IEnumerator MoveDown()
    {
        foreach (var tile in tiles)
        {
            tile.transform.localPosition = tile.startPos + new Vector3(0, 10f, 0);
        }

        yield return new WaitForSeconds(0.15f);

        levelManager.layerManager.UpdateLayerTiles(levelManager.tiles);
        foreach (var tile in tiles)
        {
            
            tile.transform.DOMove(tile.startPos, 1.25f);
            yield return null;
        }
        yield return new WaitForSeconds(1.3f);
        isPausing = false;  

    }
    

    public void PauseGame(bool ok)
    {
        isPausing = ok;
    }
    
    public IEnumerator CheckWin()
    {
        if (tiles.Count == 0 && !isPausing) 
        {
            int currentLevel = PlayerPrefs.GetInt("currentLevel");
            int maxLevel = PlayerPrefs.GetInt("maxLevel");
            PauseGame(true);
            if (currentLevel == maxLevel && maxLevel < JsonHandler.myLevels.Count())
            {
                PlayerPrefs.SetInt("maxLevel", maxLevel + 1);
            }
            if (currentLevel < maxLevel)  PlayerPrefs.SetInt("currentLevel", currentLevel + 1);
            

            yield return new WaitForSeconds(1f);
            ActionHandler.resultAction?.Invoke("WinPanel", false);
        } 
    }

    public IEnumerator CheckLose()
    {
        if (!isPausing)
        {
            PauseGame(true);
            yield return new WaitForSeconds(0.75f);
            ActionHandler.resultAction?.Invoke("LosePanel", false);
        }
    }
}


