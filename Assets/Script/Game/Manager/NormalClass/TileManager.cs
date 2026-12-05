using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class TileManager
{
    private readonly GameObject tilePrefab;
    public GameObject tileGroup;
    public int totalTiles = 0;
    public bool isCreateTileMode = false;
    
    
    public TileManager()
    {
        tilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Puzzle/Tile.prefab");
        CreateTileGroup(null);
    }

    public void CreateTileGUI()
    {
        EditorGUILayout.BeginHorizontal();
        GUILayout.Label("Total Tiles", EditorStyles.boldLabel, GUILayout.Width(100));
        EditorGUILayout.IntField(totalTiles, GUILayout.Width(50));
        EditorGUILayout.EndHorizontal();

        
        if (tilePrefab != null)
        {
            isCreateTileMode = EditorGUILayout.ToggleLeft("Create Tile", isCreateTileMode, EditorStyles.boldLabel);
        }
        else 
        {
            EditorGUILayout.HelpBox("Don't have Tile Prefab", MessageType.Error, true);
        }

        GUILayout.Space(20);
    }

    public void CreateTileGroup(Transform parent)
    {
        tileGroup = GameObject.Find("Tile Group");
        if (tileGroup == null)
        {
            tileGroup = new GameObject("Tile Group");
            tileGroup.transform.SetParent(parent);
            Undo.RegisterCreatedObjectUndo(tileGroup, "Create Tile Group");
        }
    }

    public void CreateTile(Event e, LayerManager layerManager, List<Tile> tiles)
    {
        if (isCreateTileMode)
        {
            CreateTileGroup(null);

            Vector3 spawnPosition = MouseUtility.GetMouseWorldPosition();
            spawnPosition = layerManager.NormalizePosition(spawnPosition);
            Collider2D colliderTile = Physics2D.OverlapPoint(spawnPosition);

            DestroyTile(colliderTile);
            InitTile(spawnPosition, layerManager.currentLayer * 100, tiles);

            e.Use();
        }
    }

    public void InitTile(Vector3 spawnPosition, int layer, List<Tile> tiles)
    {
        if (tileGroup == null)
        {
            Debug.LogError("tileGroup is NULL!");
            return;
        }

        if (tilePrefab == null)
        {
            Debug.LogError("tilePrefab is NULL!");
            return;
        }

        GameObject tileGameObject = (GameObject)PrefabUtility.InstantiatePrefab(tilePrefab, tileGroup.transform);
        
        tileGameObject.transform.position = spawnPosition;

        Tile tile = tileGameObject.GetComponent<Tile>();
        tile.name = "Tile " +  tiles.Count.ToString();

        tile.spr.sortingOrder = layer;
        tile.cardImage.sortingOrder = layer + 1;

        tile.AddCheckCollider();

        tiles.Add(tile);

        Undo.RegisterCreatedObjectUndo(tileGameObject, "Spawn Tile");
        Selection.activeGameObject = tileGameObject;
    }

    public void SortTile(List<Tile> tiles)
    {
        tiles.Sort((a, b) =>
        {
            if (a.spr.sortingOrder / 100 != b.spr.sortingOrder / 100) 
                return (b.spr.sortingOrder / 100).CompareTo(a.spr.sortingOrder / 100);

            if (a.transform.position.y != b.transform.position.y) 
                return b.transform.position.y.CompareTo(a.transform.position.y);

            return a.transform.position.x.CompareTo(b.transform.position.x);
        });
    }


    public void NormalizeTileGroupPos(List<Tile> tiles)
    {
        // Debug.Log("Normalize Tile Position");
        float xMax = tiles[0].transform.position.x;
        float xMin = tiles[0].transform.position.x;

        float yMax = tiles[0].transform.position.y;
        float yMin = tiles[0].transform.position.y;
        foreach (var tile in tiles)
        {
            xMax = Mathf.Max(xMax, tile.transform.position.x);
            xMin = Mathf.Min(xMin, tile.transform.position.x);

            yMax = Mathf.Max(yMax, tile.transform.position.y);
            yMin = Mathf.Min(yMin, tile.transform.position.y);
            
        }

        float posX = (xMax + xMin) / 2;
        float posY = (yMax + yMin) / 2;
        tileGroup.transform.position += new Vector3(0f, 0.8f, 0);

        float newScale = 1 - 0.1f *(xMax - xMin - 4);
        foreach (var tile in tiles)
        {
            tile.transform.position -= new Vector3(posX, posY, 0);
            tile.transform.position *= newScale;
            tile.transform.localScale = new Vector3(newScale, newScale * 8 / 7, 1f);

            tile.startPos = tile.transform.position;
            tile.startScale = tile.transform.localScale;
            tile.startOrder = tile.spr.sortingOrder;
        }
    }

    public void ClearAllTiles(List<Tile> tiles, Transform parent)
    {
        tiles.Clear();

        tileGroup = GameObject.Find("Tile Group");
        if (tileGroup != null) Undo.DestroyObjectImmediate(tileGroup);
        CreateTileGroup(parent);
    }

    private void DestroyTile(Collider2D colliderTile)
    {
        if (colliderTile == null){
            // Debug.Log("Don't find any collider");
            return;
        }
        Undo.DestroyObjectImmediate(colliderTile.gameObject);
    }
    
}
