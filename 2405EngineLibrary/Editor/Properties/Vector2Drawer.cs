using ImGuiNET;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace _2405EngineLibrary.Editor.Properties;
public class Vector2Drawer: PropertyDrawer
{
    public override void Draw(string name, object target, PropertyInfo property)
    {
        Vector2 value = (Vector2)property.GetValue(target);

        System.Numerics.Vector2 v = new(value.X, value.Y);

        if (ImGui.DragFloat2(name, ref v, 0.1f))
        {
            property.SetValue(target, new Vector2(v.X, v.Y));
        }
    }
}
