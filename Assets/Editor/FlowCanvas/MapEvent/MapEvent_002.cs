using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;

[Name("相机移动")]
[Category("地图事件")]
public class MapEvent_002 : FlowControlNode
{
    protected override void RegisterPorts()
    {
        AddValueInput<Vector2>("聚焦点", "val_0");
        AddValueInput<float>("聚焦时间", "val_1");
        AddValueInput<float>("视距", "val_2");
        AddValueInput<float>("视距时间", "val_3");
        
        AddFlowInput("", "in_1", flow => { });
        AddFlowOutput("", "out_1");
    }
}
