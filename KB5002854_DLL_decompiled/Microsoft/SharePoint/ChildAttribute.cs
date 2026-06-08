using System;

namespace Microsoft.SharePoint;

[AttributeUsage(AttributeTargets.Property)]
internal sealed class ChildAttribute : Attribute
{
	public readonly Type ChildClass;

	public ChildAttribute(Type typ)
	{
		ChildClass = typ;
	}
}
