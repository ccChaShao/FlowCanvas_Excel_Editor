using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;

[Name("等待X秒")]
[Category("地图事件")]
public class MapEvent_003 : FlowControlNode
{
    protected override void RegisterPorts()
    {
        AddValueInput<float>("等待时间", "val_0");
        
        AddFlowInput("", "in_1", flow => { });
        AddFlowOutput("", "out_1");
    }
}
