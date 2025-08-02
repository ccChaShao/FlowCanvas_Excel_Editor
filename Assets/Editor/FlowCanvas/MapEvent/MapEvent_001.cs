using FlowCanvas.Nodes;
using ParadoxNotion.Design;

[Name("触发指引")]
[Category("地图事件")]
public class MapEvent_001 : FlowControlNode
{
    protected override void RegisterPorts()
    {
        AddValueInput<string>("触发指引", "val_0");
        
        AddFlowInput("", "in_1", flow => { });
        AddFlowOutput("", "out_1");
    }
}
