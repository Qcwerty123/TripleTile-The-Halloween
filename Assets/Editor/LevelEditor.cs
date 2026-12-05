using System.Collections.Generic;
using log4net.Core;
using UnityEditor;
using UnityEngine;

public class LevelEditor : EditorWindow
{
    private LevelManager levelManager;
    

    [MenuItem("Tools/Edit Level")]
    public static void ShowWindow()
    {
        GetWindow<LevelEditor>("Edit Level");
    }

    private void OnEnable()
    {
        
        levelManager = new LevelManager();
        LoadTileList();


        SceneView.duringSceneGui += OnSceneGUI;
        Selection.selectionChanged += LoadTileList;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
        Selection.selectionChanged -= LoadTileList;
        levelManager.NewLevelInit();
    }

    private void OnGUI()
    {
        levelManager.AllGUI();
    }


    private void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;
        if (e.type == EventType.MouseDown && e.button == 0)
        {
            levelManager.tileManager.CreateTile(e, levelManager.layerManager, levelManager.tiles);
        }
        sceneView.Repaint();
    }

    public void LoadTileList()
    {
        // Debug.Log("Load List Tile");
        levelManager.tiles = new List<Tile>(FindObjectsOfType<Tile>(true));
        levelManager.tileManager.totalTiles = levelManager.tiles.Count;
        levelManager.tileManager.SortTile(levelManager.tiles);
        Repaint();  
    }
      
}
