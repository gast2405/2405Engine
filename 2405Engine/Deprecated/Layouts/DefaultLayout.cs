using _2405Engine.Editor.Tabs;
using Deprecated.Windows;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Text;

namespace Deprecated.Layouts;
public class DefaultLayout : EditorLayout
{
    private EditorWindow topLeftWindow;
    private EditorWindow bottomLeftWindow;
    private EditorWindow topRightWindow;
    private EditorWindow bottomRightWindow;
    public DefaultLayout()
    {
        topLeftWindow = new EditorWindow();
        //bottomLeftWindow = new EditorWindow();
        //topRightWindow = new EditorWindow();
        //bottomRightWindow = new EditorWindow();

        topLeftWindow.Anchor(Gum.Wireframe.Anchor.TopLeft);
        //bottomLeftWindow.Panel.Anchor(Gum.Wireframe.Anchor.BottomLeft);
        //topRightWindow.Panel.Anchor(Gum.Wireframe.Anchor.TopRight);
        //bottomRightWindow.Panel.Anchor(Gum.Wireframe.Anchor.BottomRight);

        topLeftWindow.Instantiate();
        //bottomLeftWindow.Instantiate();
        //topRightWindow.Instantiate();
        //bottomRightWindow.Instantiate();
    }
}

