using System;
using System.Collections.Generic;
using System.Text;

namespace _2405EngineLibrary.Editor.InspectorAttributes;

[AttributeUsage(AttributeTargets.Property)]
public class InspectorFieldAttribute : Attribute
{
    public string DisplayName { get; }

    public InspectorFieldAttribute(string displayName)
    {
        DisplayName = displayName;
    }
}