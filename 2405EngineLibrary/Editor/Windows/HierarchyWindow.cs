using ImGuiNET;
using _2405EngineLibrary;

namespace _2405EngineLibrary.Editor.Windows;
public class HierarchyWindow : EditorWindow
{
    private readonly GameNode rootGameNode;

    public HierarchyWindow(GameNode _rootGameNode): base()
    {
        Name = _rootGameNode.Name + " Hierarchy";
        rootGameNode = _rootGameNode;
    }

    public HierarchyWindow(string windowName, GameNode _rootGameNode): base()
    {
        Name = windowName;
        rootGameNode = _rootGameNode;
    }

    public override void draw()
    {
        base.draw();

        ImGui.Begin(Name);

        DrawHierarchyGUI(rootGameNode);

        ImGui.End();
    }

    private void DrawHierarchyGUI(GameNode rootGameNode) //loop through hierarchy
    {
        ImGuiTreeNodeFlags flag = ImGuiTreeNodeFlags.DefaultOpen;
        List<GameNode> children = rootGameNode.Children;
        if (children.Count == 0) flag = ImGuiTreeNodeFlags.Leaf;
        if (ImGui.TreeNodeEx(rootGameNode.Name, flag))
        {
            foreach (GameNode child in children)
            {
                DrawHierarchyGUI(child);
            }
            ImGui.TreePop();
        }
    }
}
