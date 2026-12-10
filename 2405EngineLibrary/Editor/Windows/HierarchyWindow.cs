using ImGuiNET;
using _2405EngineLibrary;

namespace _2405EngineLibrary.Editor.Windows;
public class HierarchyWindow : EditorWindow
{
    public Action<GameNode> OnDifferentNodeSelected;
    private readonly GameNode rootGameNode;
    private GameNode selectedNode = null;
    private InspectorWindow inspector = null;
    private Action<EditorWindow> OnCreateCallbackInspector;

    public HierarchyWindow(GameNode _rootGameNode, Action<EditorWindow> onCreateCallbackInspector = null) : base()
    {
        Name = _rootGameNode.Name + " Hierarchy";
        rootGameNode = _rootGameNode;
        OnCreateCallbackInspector = onCreateCallbackInspector;
    }

    public HierarchyWindow(string windowName, GameNode _rootGameNode, Action<EditorWindow> onCreateCallbackInspector = null) : base()
    {
        Name = windowName;
        rootGameNode = _rootGameNode;
        OnCreateCallbackInspector = onCreateCallbackInspector;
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

            if (ImGui.IsItemClicked())
            {
                if (selectedNode != rootGameNode)
                {
                    selectedNode = rootGameNode;

                    if (inspector == null) CreateInspector();

                    OnDifferentNodeSelected?.Invoke(selectedNode);
                }
            }
            
            ImGui.TreePop();
        }
    }

    private void CreateInspector()
    {
        inspector = new InspectorWindow(this);
        OnCreateCallbackInspector?.Invoke(inspector);
    }
}
