using _2405EngineLibrary.Util;
using ImGuiNET;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace _2405EngineLibrary.Editor.Properties;
public class Transform2DDrawer: PropertyDrawer
{
    private readonly Dictionary<Transform2D, bool> uniformScaleStates = new Dictionary<Transform2D, bool>();

    public override void Draw(string name, object target, PropertyInfo property)
    {
        Transform2D transform = (Transform2D)property.GetValue(target);

        if (!uniformScaleStates.ContainsKey(transform))
            uniformScaleStates[transform] = true;

        bool isUniformScale = uniformScaleStates[transform];

        ImGui.Text(name);
        ImGui.Separator();

        var position = transform.Position.ToNumerics();
        float rotation = transform.Rotation;
        var scale = transform.Scale.ToNumerics();

        if (ImGui.DragFloat2("Position", ref position, 1f))
            transform.Position = position.ToXna();

        if (ImGui.DragFloat("Rotation", ref rotation, 0.1f))
            transform.Rotation = rotation;

        if (ImGui.Checkbox("Uniform Scale", ref isUniformScale))
            uniformScaleStates[transform] = isUniformScale;

        if (isUniformScale)
        {
            float uniform = scale.X;

            if (ImGui.DragFloat("Scale", ref uniform, 0.1f))
                transform.Scale = new Vector2(uniform, uniform);
        }
        else
        {
            if (ImGui.DragFloat2("Scale", ref scale, 0.1f))
                transform.Scale = scale.ToXna();
        }
    }
}