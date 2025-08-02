using FlowCanvas.Nodes;
using ParadoxNotion.Design;

[Name("流程结束")]
[Category("流程事件")]
[Color("#03da6b")]
public class MapEvent_End : FlowControlNode
{
    protected override void RegisterPorts()
    {
        AddFlowInput("", "out_1", flow => { });
    }
}
