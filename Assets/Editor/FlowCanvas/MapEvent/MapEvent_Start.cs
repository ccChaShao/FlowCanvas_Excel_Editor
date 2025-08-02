using FlowCanvas.Nodes;
using ParadoxNotion.Design;

[Name("流程开始")]
[Category("流程事件")]
[Color("#03da6b")]
public class MapEvent_Start : FlowControlNode
{
    protected override void RegisterPorts()
    {
        AddFlowOutput("", "out_1");
    }
}
