using _2405EngineLibrary.Editor.InspectorAttributes;
using _2405EngineLibrary.Editor.Properties;
using ImGuiNET;
using Microsoft.Xna.Framework;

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

        //ImGui.Text("Name: " + selectedNode.Name);

        ImGui.Separator();

        DrawInspectorFields(selectedNode);

        ImGui.End();
    }


    /// <summary>
    /// basically pakt alle properties van de target met de InspectorFieldAttribute, checkt de type and displayed met imgui
    /// currently supports: FLOAT, INT, BOOL, STRING, VECTOR2, VECTOR3, VECTOR4, COLOR, ENUM.
    /// 
    /// 
    /// Feedback van valentijn:
    /// Is slimmer om hier een handler voor te maken, deze class hoort niks te weten van variable types dus ik ga hier individuele classes van maken.
    /// </summary>
    //TODO: verwerk feedback van valentijn
    private void DrawInspectorFields(object target)
    {
        var properties = target.GetType().GetProperties(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        foreach (var property in properties)
        {
            var attribute = Attribute.GetCustomAttribute(property, typeof(InspectorFieldAttribute)) as InspectorFieldAttribute;

            if (attribute == null || !property.CanRead) continue;

            var drawer = PropertyDrawerRegistry.GetDrawer(property.PropertyType);

            if (drawer != null) //deze drawer handles custom property cases
            {
                drawer.Draw(attribute.DisplayName, target, property);
                continue;
            }

            string name = attribute.DisplayName;
            Type type = property.PropertyType;
            object value = property.GetValue(target);

            // FLOAT
            if (type == typeof(float))
            {
                float v = (float)value;

                if (ImGui.DragFloat(name, ref v, 0.1f))
                    property.SetValue(target, v);
            }

            // INT
            else if (type == typeof(int))
            {
                int v = (int)value;

                if (ImGui.DragInt(name, ref v, 1f))
                    property.SetValue(target, v);
            }

            // BOOL
            else if (type == typeof(bool))
            {
                bool v = (bool)value;

                if (ImGui.Checkbox(name, ref v))
                    property.SetValue(target, v);
            }

            // STRING
            else if (type == typeof(string))
            {
                string v = (string)value ?? "";

                if (ImGui.InputText(name, ref v, 256))
                    property.SetValue(target, v);
            }

            // VECTOR2
            else if (type == typeof(Vector2))
            {
                Vector2 v = (Vector2)value;
                System.Numerics.Vector2 n = new(v.X, v.Y);

                if (ImGui.DragFloat2(name, ref n, 0.1f))
                    property.SetValue(target, new Vector2(n.X, n.Y));
            }

            // VECTOR3
            else if (type == typeof(Vector3))
            {
                Vector3 v = (Vector3)value;
                System.Numerics.Vector3 n = new(v.X, v.Y, v.Z);

                if (ImGui.DragFloat3(name, ref n, 0.1f))
                    property.SetValue(target, new Vector3(n.X, n.Y, n.Z));
            }

            // VECTOR4
            else if (type == typeof(Vector4))
            {
                Vector4 v = (Vector4)value;
                System.Numerics.Vector4 n = new(v.X, v.Y, v.Z, v.W);

                if (ImGui.DragFloat4(name, ref n, 0.1f))
                    property.SetValue(target, new Vector4(n.X, n.Y, n.Z, n.W));
            }

            // COLOR
            else if (type == typeof(Color))
            {
                Color v = (Color)value;

                System.Numerics.Vector4 n = new(
                    v.R / 255f,
                    v.G / 255f,
                    v.B / 255f,
                    v.A / 255f
                );

                if (ImGui.ColorEdit4(name, ref n))
                {
                    property.SetValue(target, new Color(
                        n.X, n.Y, n.Z, n.W
                    ));
                }
            }

            // ENUM
            else if (type.IsEnum)
            {
                var values = Enum.GetValues(type);
                int currentIndex = Array.IndexOf(values, value);

                string[] names = Enum.GetNames(type);

                if (ImGui.Combo(name, ref currentIndex, names, names.Length))
                {
                    property.SetValue(target, values.GetValue(currentIndex));
                }
            }
        }
    }

    private void AssignNode(GameNode node)
    {
        selectedNode = node;
    }
}
