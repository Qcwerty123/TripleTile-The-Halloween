using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class BasePanel : MonoBehaviour
{
    protected UIManager uiManager;
    public void Init(UIManager manager) => uiManager = manager;
}
