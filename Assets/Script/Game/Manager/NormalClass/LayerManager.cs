using UnityEditor;
using System.Collections.Generic;
using UnityEngine;

public class LayerManager
{
    public bool isEditLayer = false;
    public int totalLayers = 1;
    public int currentLayer;
    
    public void EditLayerGUI(List<Tile> tiles)
    {
        isEditLayer = EditorGUILayout.BeginToggleGroup("Edit Layer", isEditLayer);
        EditorGUI.indentLevel++;

        EditorGUILayout.BeginHorizontal();

        EditorGUILayout.LabelField("Number of Layers", GUILayout.Width(125));
        
        GUILayout.FlexibleSpace();
        EditorGUI.indentLevel--;

        int checkLayer = currentLayer;
        
        if (GUILayout.Button("-", GUILayout.Width(25)))
        {
            totalLayers = Mathf.Max(1, totalLayers - 1);
        }
        totalLayers = EditorGUILayout.IntField(totalLayers, GUILayout.Width(50));
        if (GUILayout.Button("+", GUILayout.Width(25)))
        {
            totalLayers++;
            currentLayer = totalLayers;
        }

        EditorGUI.indentLevel++;
        EditorGUILayout.EndHorizontal();
        
        
        EditorGUILayout.BeginHorizontal();
    
        EditorGUILayout.LabelField("Current Layers", GUILayout.Width(125));

        GUILayout.FlexibleSpace();

        currentLayer = EditorGUILayout.IntSlider(currentLayer, 1, totalLayers, GUILayout.Width(175));
        currentLayer = Mathf.Min(totalLayers, currentLayer);

        if (checkLayer != currentLayer) AdjustLayer(tiles);

        EditorGUILayout.EndHorizontal();

        EditorGUI.indentLevel--;
        EditorGUILayout.EndToggleGroup();

        GUILayout.Space(20);
    }

    public void AdjustLayer(List<Tile> tiles)
    {
        foreach (var tile in tiles)
        {
            if (tile.spr.sortingOrder > currentLayer * 100 + 99)
            {
                tile.transform.gameObject.SetActive(false);
            }
            else if (tile.spr.sortingOrder < currentLayer * 100)
            {
                tile.myCollider.enabled = false;
                tile.ChangeColor(0.6f);
            }
            else
            {
                tile.myCollider.enabled = true;
                tile.transform.gameObject.SetActive(true);
                tile.ChangeColor(1f);
            }
        }
    }

    public Vector3 NormalizePosition(Vector3 position)
    {
        position.x = LayerPosition(position.x);
        position.y = LayerPosition(position.y);
        
        position = new Vector3(position.x, position.y, 0f);
        return position;
    }

    private float LayerPosition(float position)
    {
        float normalizePos = Mathf.FloorToInt(position);
        if (currentLayer % 2 == 0)
        {
            if (position - normalizePos > 0.5f)
            {
                normalizePos = Mathf.CeilToInt(position);
            }
            else 
            {
                normalizePos = Mathf.FloorToInt(position);
            }
        }
        else
        {
            normalizePos += 0.5f;
        }
        return normalizePos;
    } 


    public void UpdateLayerTiles(List<Tile> tiles)
    {
        foreach (var tile in tiles)
        {
            if (tile.IsActive())
            {
                tile.ChangeColor(1);
                tile.myCollider.enabled = true;
            }
            else
            {
                tile.ChangeColor(0.6f);
                tile.myCollider.enabled = false;
            }
        }
    }
}
