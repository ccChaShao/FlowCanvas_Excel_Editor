using System.Collections;
using System.Collections.Generic;
using FlowCanvas.Nodes;
using ParadoxNotion.Design;
using UnityEngine;

[Name("同时触发")]
[Category("流程事件")]
[Color("#03da6b")]
public class MapEvent_SameTimes : FlowControlNode
{
    [SerializeField, ExposeField, GatherPortsCallback, MinValue(2), DelayedField]
    private int outCount = 2;

    protected override void RegisterPorts() {
        for ( var i = 0; i < outCount; i++ ) {
            AddFlowOutput(i.ToString(), $"out_{i + 1}");
        }
        AddFlowInput("", "in_1", flow => { });
    }
}
