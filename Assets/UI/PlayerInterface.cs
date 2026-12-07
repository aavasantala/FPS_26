using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerInterface : EditorWindow
{
    [SerializeField]
    private VisualTreeAsset m_VisualTreeAsset = default;

    [MenuItem("Window/UI Toolkit/PlayerInterface")]
    public static void ShowExample()
    {
        PlayerInterface wnd = GetWindow<PlayerInterface>();
        
    }

    
}
