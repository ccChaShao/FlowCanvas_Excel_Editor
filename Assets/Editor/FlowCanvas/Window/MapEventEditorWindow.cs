using System;
using System.Collections;
using System.Collections.Generic;
using FlowCanvas;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using NodeCanvas.Framework;
using UnityEngine.UIElements;
using FlowCanvasEditor = NodeCanvas.Editor;

public partial class MapEventEditorWindow : FlowCanvasEditor.GraphEditor
{
    [MenuItem("Window/地图事件编辑器")]
    static void Open() => GetWindow<MapEventEditorWindow>();

    private const int PanelWidth = 400;
    private const int SideMargin = 5;
        
    [SerializeField]
    private FlowScript flowScript;
    [SerializeField]
    private MapEventEditorPanel panel;
    
    protected override void OnEnableInside()
    {
        // 自定义信息
        titleContent = new GUIContent("地图事件编辑界面", FlowCanvasEditor.StyleSheet.canvasIcon);
        leftMargin = PanelWidth;
        
        if (!panel)
        {
            panel = CreateInstance<MapEventEditorPanel>();
        }
        panel.Init();

        flowScript = AssetDatabase.LoadAssetAtPath<FlowScript>("Assets/Datas/FlowScript.asset");
        flowScript.name = "地图事件";
        MapEventConst.flowScript = flowScript;
        SetReferences(flowScript);
    }

    protected override void OnGUIInside()
    {
        GUILayout.BeginArea(new Rect(SideMargin, 0, PanelWidth - SideMargin, position.height - SideMargin));
        panel?.ImgGUI();
        GUILayout.EndArea();
    }
}
