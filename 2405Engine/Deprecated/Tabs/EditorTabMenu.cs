using _2405Engine.Editor.Windows;
using _2405EngineLibrary.Input;
using Gum.Forms.Controls;
using System;
using System.Collections.Generic;
using System.Text;
using Deprecated;

namespace Deprecated.Tabs;
public class EditorTabMenu : EditorStackPanel
{
    private EditorTabManager tabManager;

    public EditorTabMenu(EditorTabManager _tabManager)
    {
        tabManager = _tabManager;
        Orientation = Orientation.Horizontal;
        Spacing = 5;

        tabManager.TabAdded += AddTabButton;

        foreach (EditorTab tab in tabManager.Tabs)
        {
            AddTabButton(tab);
        }
    }

    private void AddTabButton(EditorTab tab)
    {
        Button button = new EditorButton();

        button.Text = tab.Name;

        // left click
        button.Click += (sender, args) =>
        {
            tabManager.SwitchTab(tab);
        };

        // right click
        button.Visual.RightClick += (sender, args) =>
        {
            //button.Click = null;
            tabManager.RemoveTab(tab);
            RemoveChild(button);
        };

        AddChild(button);
    }
}
