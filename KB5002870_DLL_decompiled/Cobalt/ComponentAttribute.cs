using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Field)]
public class ComponentAttribute : Attribute
{
	public ComponentCategory Category { get; private set; }

	public ComponentAttribute(ComponentCategory category)
	{
		Category = category;
	}
}
