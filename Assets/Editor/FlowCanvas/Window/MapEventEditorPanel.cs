using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Sirenix.OdinInspector;
using Sirenix.OdinInspector.Editor;
using Unity.VisualScripting;
using UnityEngine;
using OfficeOpenXml;
using System.IO;
using System.Text;
using Unity.Plastic.Newtonsoft.Json.Linq;

public class MapEventEditorPanel : OdinEditorWindow
{
    #region 配置面板
    
    [Title("配置面板"), SerializeField, HideLabel]
    private ConfigPanel configPanel;

    [Serializable]
    public class ConfigPanel
    {
        private MapEventEditorPanel m_Panel;

        public ConfigPanel(MapEventEditorPanel panel)
        {
            m_Panel = panel;
        }
        
        [LabelText("配置表路径")]
        public string xlsName = "MapConfig";
        public string sheetName = "Map1";
    }

    #endregion
    
    #region 编辑面板    
    
    [Title("编辑面板"), SerializeField, HideLabel]
    private EventEditPanel eventEditPanel;

    [Serializable]
    public class EventEditPanel
    {
        private MapEventEditorPanel m_Panel;

        public EventEditPanel(MapEventEditorPanel panel)
        {
            m_Panel = panel;
        }
        
        [Button(ButtonSizes.Large, Name = "导出到Excel")]
        public void SaveNode()
        {
            string json = SaveFlowGraph();  
            JObject jObject = JObject.Parse(json);
            
            Dictionary<string, JToken> nodeDic = new ();
            
            // node处理
            JToken nodesToken = jObject["nodes"];
            if (nodesToken != null)
            {
                // 数据写入
                var jArray = JArray.Parse(nodesToken.ToString());
                foreach (var n in jArray)
                {
                    JToken id = n["$id"];
                    if (id == null)
                    {
                        continue;
                    }
                    nodeDic[id.ToString()] = n; 
                }
            }   
            
            // connections处理
            JToken connectionsToken = jObject["connections"];
            if (connectionsToken != null)
            {
                var jArray = JArray.Parse(connectionsToken.ToString());
                for (int i = 0; i < jArray.Count; i++)
                {
                    var c = jArray[i];
                    JToken targetId = c["_targetNode"]["$ref"];
                    JToken sourceId = c["_sourceNode"]["$ref"];

                    var suc = nodeDic.TryGetValue(targetId.ToString(), out JToken node);
                    if (!suc)
                    {
                        continue;
                    }
                    
                    // excel 写入
                    string xlsPath = $"{GetProjectPath()}/xls/{m_Panel.configPanel.xlsName}.xlsx";
                    Debug.Log("Excel 文件已生成: " + xlsPath);
                    FileInfo file = new FileInfo(xlsPath);
        
                    using (ExcelPackage package = new ExcelPackage(file))
                    {
                        // 添加新工作表
                        ExcelWorksheet sheet = package.Workbook.Worksheets[m_Panel.configPanel.sheetName];
                        
                        // 组件参数解析
                        StringBuilder paramsVal = new StringBuilder();
                        string type = node["$type"].ToString();
                        // 参数数量最大为50
                        for (int j = 0; j < 50; j++)
                        {
                            JToken input = node["_inputPortValues"];
                            if (input == null)
                            {
                                break;
                            }
                            JToken val = input[$"val_{j}"];
                            if (val == null)
                            {
                                break;
                            }

                            // 后续拆离，采用注册方式解析
                            switch (val["$type"].ToString())
                            {
                                case "System.String":
                                case "System.Single":
                                {
                                    paramsVal.Append($"{val["$content"].ToString()}|");
                                    break;
                                }
                                case "UnityEngine.Vector2":
                                {
                                    paramsVal.Append($"{val["x"].ToString()}|");
                                    paramsVal.Append($"{val["y"].ToString()}|");
                                    break;
                                }
                            }
                        }
            
                        // 写入数据行
                        sheet.Cells[i+2, 1].Value = targetId.ToString();    // name
                        sheet.Cells[i+2, 2].Value = sourceId.ToString();    // source
                        sheet.Cells[i+2, 3].Value = type;                   // comp      
                        sheet.Cells[i+2, 4].Value = paramsVal.ToString();   // paramsVal
            
                        package.Save(); // 保存文件
                    }
                }
            }
        }
    }

    #endregion

    #region 工具函数

    public static bool LoadFlowGraph(string json)
    {
        if (!MapEventConst.flowScript)
        {
            return false;
        }
        MapEventConst.flowScript.Deserialize(json, null, true);
        return true;
    }

    public static string SaveFlowGraph()
    {
        if (!MapEventConst.flowScript)
        {
            return "";
        }
        var json = MapEventConst.flowScript.Serialize(null);
        return json;
    }

    public static string GetProjectPath()
    {
        // 获取 Assets 文件夹路径（如：D:/Project/Assets）
        string assetsPath = Application.dataPath; 
        
        // 回退到项目根目录（移除 "/Assets"）
        string projectRoot = Directory.GetParent(assetsPath).FullName; 

        return projectRoot;
    }

    #endregion

    #region 生命周期

    public void Init()
    {
        eventEditPanel = new EventEditPanel(this);
        configPanel = new ConfigPanel(this);
    }

    public void ImgGUI()
    {
        base.OnImGUI();
    }

    #endregion
}
