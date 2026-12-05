using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapManager : MonoBehaviour
{
    public List<GameObject> levelPrefabs;
    private readonly List<MapLevel> mapLevels = new();

    [SerializeField] private Transform content;
    public ScrollRect scrollRect;

    public void Awake()
    {
        // float screenWidth = Screen.width;
        // float screenHeight = Screen.height;

        int curIndexMax = 0;
        for (int i = 0; i < levelPrefabs.Count; i++)
        {
            GameObject map = Instantiate(levelPrefabs[i], content);
            map.transform.SetSiblingIndex(0);
            map.GetComponent<RectTransform>().sizeDelta = new Vector2(1080 , 1920);
            
            MapLevel mapLevel = map.GetComponent<MapLevel>();
            mapLevel.Init(curIndexMax + 1);
            
            mapLevels.Add(mapLevel);
            curIndexMax += mapLevel.totalLevels;
        }

        StartCoroutine(RestoreScrollPosition());

    }

    private IEnumerator RestoreScrollPosition()
    {
        yield return null;
        Canvas.ForceUpdateCanvases();

        float savedPos = PlayerPrefs.GetFloat("MapScrollPos", 0f);
        scrollRect.verticalNormalizedPosition = savedPos;
    }


    private void OnDestroy()
    {
        PlayerPrefs.SetFloat("MapScrollPos", scrollRect.verticalNormalizedPosition);
        PlayerPrefs.Save();
    }
}
