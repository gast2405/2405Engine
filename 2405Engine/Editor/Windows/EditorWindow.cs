using _2405Engine.Editor.Tabs;
using _2405Engine.Editor.UI;
using _2405Engine;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using _2405EngineLibrary.Input;

namespace _2405Engine.Editor.Windows;
public class EditorWindow : EditorPanel
{

    public bool IsDraggable { get; private set; }

    public Panel ContentPanel { get; private set; }

    public EditorTabManager TabManager { get; private set; }

    private EditorTabMenu tabMenu;

    private bool isDestroyed;

    private bool isDraggin {
        get
        {
            return IsDraggable && Core.Input.Mouse.IsButtonDown(MouseButton.Left) && tabMenu.InsidePanel(Core.Input.Mouse.Position); 
        }
    }

    public EditorWindow(float width = 100f, float height = 100f)
    {
        Height = height;
        Width = width;
        IsDraggable = true;

        ContentPanel = new Panel
        {
            X = 0,
            Y = 35,
            Width = width,
            Height = height - 35
        };

        AddChild(ContentPanel);
    }

    public virtual void Instantiate()
    {
        TabManager = new EditorTabManager();

        tabMenu = new EditorTabMenu(TabManager);

        AddChild(tabMenu);

        TabManager.AddTab(new DefaultEditorTab(this));

        //destroys the window if all tabs are removed
        TabManager.AllTabsRemoved += Destroy; 

        Core.EditorGui.AddChild(this);
    }

    public override void Update(GameTime gameTime)
    {
        base.Update(gameTime);
        if (isDraggin) {
            Position = Core.Input.Mouse.Position;
        }
    }

    public void Destroy()
    {
        if (isDestroyed) return;
        isDestroyed = true;
        Core.EditorGui.RemoveChild(this);
    }
}

