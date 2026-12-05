using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelButton : MonoBehaviour
{
    public int levelIndex;

    public bool isUnlocked = false;
    public GameObject locked;
    public GameObject star;

    public void Init(int index)
    {
        levelIndex = index;

        TextMeshProUGUI lvText = GetComponentInChildren<TextMeshProUGUI>();
        lvText.text = index.ToString();
    }

    public void OpenLevel(bool isOpen)
    {
        isUnlocked = true;
        locked.SetActive(!isOpen);
        star.SetActive(isOpen);
    }
}
