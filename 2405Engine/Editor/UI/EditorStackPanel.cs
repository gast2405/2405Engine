using Gum.Forms.Controls;
using Gum.GueDeriving;
using Microsoft.Xna.Framework;
using _2405EngineLibrary.Util;
using System;
using System.Collections.Generic;
using System.Text;

namespace _2405Engine.Editor.UI;
public class EditorStackPanel: StackPanel
{
    public Vector2 TopLeft 
    { 
        get 
        {
            return new Vector2(X, Y);
        }
    }
    public Vector2 TopRight
    {
        get
        {
            return new Vector2(X + Width, Y);
        }
    }
    public Vector2 BottomLeft
    {
        get
        {
            return new Vector2(X, Y + Height);
        }
    }
    public Vector2 BottomRight
    {
        get
        {
            return new Vector2(X + Width, Y + Height);
        }
    }

    public EditorStackPanel() : base()
    {
        //Visual.WidthUnits = Gum.DataTypes.DimensionUnitType.RelativeToParent;
        //Visual.HeightUnits = Gum.DataTypes.DimensionUnitType.RelativeToParent;
        //Anchor(Gum.Wireframe.Anchor.Center);

        // add background
        //var background = new ColoredRectangleRuntime();
        //background.Dock(Gum.Wireframe.Dock.Fill);
        //background.Color = new Color(30, 30, 36);
        //AddChild(background);
    }

    public bool InsidePanel(Vector2 pos) => Vector2Extension.IsGreaterAndEqual(pos, new Vector2(X, Y)) && Vector2Extension.IsLessAndEqual(pos, new Vector2(X, Y));
}
