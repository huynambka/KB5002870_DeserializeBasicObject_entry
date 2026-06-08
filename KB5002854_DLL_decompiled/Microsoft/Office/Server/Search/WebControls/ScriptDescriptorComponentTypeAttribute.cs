using System;

namespace Microsoft.Office.Server.Search.WebControls;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
public sealed class ScriptDescriptorComponentTypeAttribute : Attribute
{
	private string _componentType;

	public string ComponentType
	{
		get
		{
			return _componentType;
		}
		set
		{
			_componentType = value;
		}
	}

	public ScriptDescriptorComponentTypeAttribute()
	{
	}

	public ScriptDescriptorComponentTypeAttribute(string componentType)
	{
		_componentType = componentType;
	}

	public override bool IsDefaultAttribute()
	{
		return ComponentType == null;
	}
}
