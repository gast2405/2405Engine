using _2405Engine.Editor.Layouts;
using Deprecated.Windows;
using Gum.Forms.Controls;
namespace Deprecated.Tabs;
public class InspectorTab : EditorTab
{
    public InspectorTab(EditorWindow ownerWindow) : base(ownerWindow)
    {
        
    }

    public override void Initialize()
    {
        base.Initialize();
        var title = new TextBox();
        title.Text = "Hello this is the way better inspector";
        TabPanel.AddChild(title);
    }
    protected override string GetName()
    {
        return "Inspector";
    }
}
