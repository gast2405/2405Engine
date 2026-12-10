using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Text;

namespace _2405EngineLibrary.Editor.Windows;
public class InspectorWindow: EditorWindow
{
    private HierarchyWindow hierarchy;
    private GameNode selectedNode = null;

    public InspectorWindow(HierarchyWindow _hierarchy) : base()
    {
        hierarchy = _hierarchy;
        Name = "Inspector of " + hierarchy.Name;
        hierarchy.OnDifferentNodeSelected += AssignNode;
    }
    public InspectorWindow(string windowName, HierarchyWindow _hierarchy) : base()
    {
        hierarchy = _hierarchy;
        Name = windowName;
        hierarchy.OnDifferentNodeSelected += AssignNode;
    }

    public override void draw()
    {
        base.draw();

        if (selectedNode == null) return;

        ImGui.Begin(Name);

        ImGui.Text("Inspector of: " + selectedNode.Name);

        ImGui.End();
    }

    private void AssignNode(GameNode node)
    {
        selectedNode = node;
    }
}
