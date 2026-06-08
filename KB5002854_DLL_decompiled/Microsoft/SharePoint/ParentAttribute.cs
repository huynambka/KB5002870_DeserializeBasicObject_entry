using System;

namespace Microsoft.SharePoint;

[AttributeUsage(AttributeTargets.Class)]
internal sealed class ParentAttribute : Attribute
{
	public readonly Type ParentClass;

	public ParentAttribute(Type typ)
	{
		ParentClass = typ;
	}
}
