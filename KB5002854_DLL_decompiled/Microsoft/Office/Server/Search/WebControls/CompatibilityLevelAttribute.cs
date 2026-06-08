using System;

namespace Microsoft.Office.Server.Search.WebControls;

[AttributeUsage(AttributeTargets.Property)]
public sealed class CompatibilityLevelAttribute : Attribute
{
	private int _compatibilityLevel = -1;

	public int CompatibilityLevel => _compatibilityLevel;

	public CompatibilityLevelAttribute()
	{
	}

	public CompatibilityLevelAttribute(int compatibilityLevel)
	{
		_compatibilityLevel = compatibilityLevel;
	}

	public override bool IsDefaultAttribute()
	{
		return _compatibilityLevel == -1;
	}
}
