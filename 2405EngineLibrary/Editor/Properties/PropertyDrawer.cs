using System;
using System.Collections.Generic;
using System.Text;

namespace _2405EngineLibrary.Editor.Properties;
public abstract class PropertyDrawer
{
    public abstract void Draw(string name, object target, System.Reflection.PropertyInfo property);
}
