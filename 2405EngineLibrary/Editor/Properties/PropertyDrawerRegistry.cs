using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;

namespace _2405EngineLibrary.Editor.Properties;
public class PropertyDrawerRegistry
{
    private static readonly Dictionary<Type, PropertyDrawer> drawers = new();

    static PropertyDrawerRegistry()
    {
        Register(typeof(Vector2), new Vector2Drawer());
        Register(typeof(Transform2D), new Transform2DDrawer());
    }

    public static void Register(Type type, PropertyDrawer drawer)
    {
        drawers[type] = drawer;
    }

    public static PropertyDrawer GetDrawer(Type type)
    {
        drawers.TryGetValue(type, out var drawer);
        return drawer;
    }
}
