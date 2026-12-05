using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Unity.VisualScripting;

public class UIManager : MonoBehaviour
{
    public Transform mainCanvas;
    public Transform popUpCanvas;
    public List<GameObject> panelPrefabs = new();

    private GameObject mainPanel;
    private GameObject popUpPanel;
    private GameObject loadScenePanel;

    private void Awake()
    {
        Init();
    }

    private void OnEnable()
    {
        ActionHandler.resultAction += TurnOnPopUp;
        MapLevel.play += DoLoadScene;
    }

    private void OnDisable()
    {
        ActionHandler.resultAction -= TurnOnPopUp;
        MapLevel.play -= DoLoadScene;
    }

    private void Init()
    {
        if (SceneManager.GetActiveScene().name == "MainMenu")
        {
            GameObject panel = CreatePanel("MainMenu", mainCanvas);
            mainPanel = panel;
            LoadSceneEffect(1, 0, 1f, false);
            AudioManager.OnPlayMusic?.Invoke(AudioType.BackgroundMenu);
        }
        else
        {
            GameObject panel = CreatePanel("MainPlay", mainCanvas);
            mainPanel = panel;
            LoadSceneEffect(1, 0, 2f, false);
            AudioManager.OnPlayMusic?.Invoke(AudioType.BackgroundPlay);
        }
    }

    public void TurnOnPopUp(string _panel, bool backPanel)
    {
        if (_panel == null) return;
        if (SceneManager.GetActiveScene().name == "MainPlay") GameManager.instance.PauseGame(true);

        if (backPanel) LoadSceneEffect(0, 0.85f, 0.5f, true);
        popUpPanel = CreatePanel(_panel, popUpCanvas);
        if (_panel != "WinPanel" || _panel != "LosePanel") {
            popUpPanel.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            popUpPanel.transform.DOScale(1f, 0.5f).SetEase(Ease.OutSine);
        }

        SwitchButton(mainPanel, false);
    }

    public void TurnOffPopUp()
    {
        if (popUpPanel == null) return; 
        LoadSceneEffect(0.85f, 0, 0.5f, false);
        popUpPanel.transform.DOScale(Vector3.zero, 0.5f).OnStart(() => 
        {
            SwitchButton(mainPanel, true);
            SwitchButton(popUpPanel, false);
        }).OnComplete(() =>
        {
            popUpPanel.transform.DOKill();
            Destroy(popUpPanel);
            popUpPanel = null;
            if (SceneManager.GetActiveScene().name == "MainPlay") GameManager.instance.PauseGame(false);
        });
    }

    private GameObject CreatePanel(string panelName, Transform canvas)
    {
        GameObject prefab = panelPrefabs.Find(p => p.name == panelName);
        if (prefab == null) return null;

        GameObject panel = Instantiate(prefab, canvas);
        panel.GetComponent<BasePanel>()?.Init(this);
        return panel;
    }

    private void SwitchButton(GameObject panel, bool state)
    {
        if (panel == null) return;
        foreach (Button button in panel.GetComponentsInChildren<Button>())
        {
            button.interactable = state;
        }
    }

    private void LoadSceneEffect(float stAlpha, float edAlpha, float duration, bool hold)
    {
        if (loadScenePanel != null) 
        {
            loadScenePanel.transform.DOKill();
            Destroy(loadScenePanel);
        }
        loadScenePanel = CreatePanel("LoadScenePanel", popUpCanvas);

        if (loadScenePanel == null) return;
        
        loadScenePanel.transform.DOKill();
        Image img = loadScenePanel.GetComponent<Image>();
        img.color = new Color(0, 0, 0, stAlpha);
        img.DOKill();
        img.DOColor(new Color(0, 0, 0, edAlpha), duration)
            .OnComplete(() =>
            {
                if (!hold) 
                {
                    loadScenePanel.transform.DOKill();
                    Destroy(loadScenePanel, 0.5f);
                    loadScenePanel = null;
                }
            });
    }

    public void DoLoadScene(string _scence)
    {
        StartCoroutine(Load(_scence));
    }

    private IEnumerator Load(string _scence)
    {
        TurnOffPopUp();
        yield return new WaitForSeconds(0.5f);
        LoadSceneEffect(0, 1, 1, true);
        if (SceneManager.GetActiveScene().name == "MainPlay") GameManager.instance.PauseGame(true);
        
        yield return new WaitForSeconds(1.1f);
        SceneManager.LoadScene(_scence); 
    }

    public void DoLoadPanel(string _panel)
    {
        StartCoroutine(LoadPanel(_panel));
    }

    private IEnumerator LoadPanel(string _panel)
    {
        LoadSceneEffect(0, 1, 0.5f, true);
        yield return new WaitForSeconds(0.5f);
         
        Destroy(mainPanel);
        mainPanel = CreatePanel(_panel, mainCanvas);
        LoadSceneEffect(1, 0, 0.5f, false);
    }
    
}
