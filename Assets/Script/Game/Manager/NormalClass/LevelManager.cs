#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
#endif

using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System;

public class LevelManager
{
    public TileManager tileManager;
    public LayerManager layerManager;
    public CardManager cardManager;
    public EnemyManager enemyManager;

    public List<Tile> tiles;
    public LevelData levelData;
    private string levelName;
    private string importPath;
    private bool isCreateNewLevel;

    private bool canLoadLevel;

    private Vector2 scrollPosition;
    
    public LevelManager()
    {
        JsonHandler.Init();
        tiles = new List<Tile>();
        levelName = "New Level";
        levelData = new LevelData();
        importPath = null;
        isCreateNewLevel = true;
        canLoadLevel = true;

        tileManager = new TileManager();
        layerManager = new LayerManager();
        cardManager = new CardManager();
        enemyManager = new EnemyManager();
    }

    public void AllGUI()
    {
        scrollPosition = EditorGUILayout.BeginScrollView(scrollPosition);
       
        EditLevelGUI();
        tileManager.CreateTileGUI();
        layerManager.EditLayerGUI(tiles);
        cardManager.EditCardDataGUI(levelData.cardDatas, tiles);
        //enemyManager.EditEnemyDataGUI(levelData.waveDatas);

        EditorGUILayout.EndScrollView();
    }

    public void EditLevelGUI()
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("File Level Edit:", EditorStyles.largeLabel);
        EditorGUILayout.TextField(Path.GetFileNameWithoutExtension(importPath));
        EditorGUILayout.EndHorizontal();

        isCreateNewLevel = EditorGUILayout.ToggleLeft("Create New Level", isCreateNewLevel, EditorStyles.boldLabel);
        if (isCreateNewLevel)
        {
            EditorGUI.indentLevel++;
            levelName = EditorGUILayout.TextField("Enter Level Name", levelName);

            bool eraseAll = false;
            eraseAll = EditorGUILayout.Toggle("Initialize New Level", eraseAll);
            if (eraseAll) NewLevelInit();

            EditorGUI.indentLevel--;

        }

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Import Level"))
        {
            isCreateNewLevel = false;
            tileManager.isCreateTileMode = false;
            ImportJsonFile();
        }

        if (GUILayout.Button("Save Level"))
        {
            SaveLevel(importPath);
        }
        
        if (GUILayout.Button("Load Level"))
        {
            _= DelayLoad();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(20);
    }

    public void NewLevelInit()
    {
        importPath = null;
        levelName = "New Level";
        tileManager.ClearAllTiles(tiles, null);
        levelData = new LevelData();
        layerManager.currentLayer = layerManager.totalLayers = 1;
    }

    public void ImportJsonFile()
    {
        string path = EditorUtility.OpenFilePanel("Select Level File", "", "json");
        if (string.IsNullOrEmpty(path) || path == importPath) return;
        importPath = path;
        _= DelayLoad();
        Debug.Log("Import Success");
    }

    private void SaveLevel(string path)
    {
        tileManager.SortTile(tiles);
        levelData.tileDatas.Clear();

        foreach (var tile in tiles)
        {
            levelData.tileDatas.Add(new TileData(tile.spr.sortingOrder, tile.transform.position));
        }

        if (levelData.tileDatas.Count == 0)
        {
            Debug.LogError("Cannot save an empty level!");
            return;
        }

        
        string json = JsonUtility.ToJson(levelData, true);
        
        string oldName = Path.GetFileNameWithoutExtension(path);
        string newPath = Path.Combine(JsonHandler.folderPath, levelName + ".json");
            
        if (File.Exists(newPath) && levelName != oldName)
        {
            Debug.LogError("This file has already existed. Choose another file name!");
            return;
        } 

        File.WriteAllText(newPath, json);
        importPath = newPath;

        Debug.Log("Save Success");
        EditorApplication.delayCall += () => AssetDatabase.Refresh();
        
    }

    private async Task DelayLoad()
    {
        if (!canLoadLevel) return;
        canLoadLevel = false;
        await Task.Delay(250);
        LoadLevel(importPath, null);
        canLoadLevel = true;
    }

    public void LoadLevel(string path, Transform parent)
    {
        if (!File.Exists(path))
        {
            Debug.LogError("Don't have this file!");
            return;
        }
        FileInfo fileInfo = new FileInfo(path);
        if (fileInfo.Length == 0)
        {
            Debug.LogError("Cannot load an empty level file!");
            return;
        }

        tileManager.isCreateTileMode = false;

        string json = File.ReadAllText(path);
        levelName = Path.GetFileNameWithoutExtension(path);

        levelData = JsonUtility.FromJson<LevelData>(json);

        // Cập nhật lại danh sách card data nếu add thêm loại CardType mới
        if (levelData.cardDatas.Count != Enum.GetValues(typeof(CardType)).Length)
        {
            levelData.cardDatas = CardData.UpdateNewCardType(levelData.cardDatas);
        }
        
        // Cập nhật lại danh sách wave data nếu add thêm loại EnemyType mới
        if (levelData.waveDatas.Count != 0 && levelData.waveDatas[0].enemyData.Count != Enum.GetValues(typeof(EnemyType)).Length)
        {
            levelData.waveDatas = WaveData.UpdateNewEnemyType(levelData.waveDatas);
        }

        tileManager.ClearAllTiles(tiles, parent);

        if (levelData != null)
        {
        
            int maxLayer = levelData.tileDatas[0].sortingOrderSpr / 100;
            int count = 0;
            foreach (var tileData in levelData.tileDatas)
            {
                if (maxLayer > (tileData.sortingOrderSpr / 100))
                {
                    maxLayer = tileData.sortingOrderSpr / 100;
                    count = 0;
                }
                tileManager.InitTile(tileData.spawnPosition, (tileData.sortingOrderSpr / 100) * 100 + count, tiles);
                count+=2;
                 
            }
            layerManager.currentLayer = layerManager.totalLayers = levelData.tileDatas[0].sortingOrderSpr / 100;
            layerManager.AdjustLayer(tiles);
            cardManager.RandomCards(levelData.cardDatas, tiles);
        }
            
        Debug.Log("Load Success");
    }

    public void UpdateHierachy()
    {
        #if UNITY_EDITOR

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorApplication.RepaintHierarchyWindow();
        AssetDatabase.Refresh();

        #endif
    }
}
