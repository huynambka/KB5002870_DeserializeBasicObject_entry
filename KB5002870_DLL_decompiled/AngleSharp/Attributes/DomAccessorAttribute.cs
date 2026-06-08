using System;

namespace AngleSharp.Attributes;

[AttributeUsage(AttributeTargets.Method | AttributeTargets.Property)]
public sealed class DomAccessorAttribute : Attribute
{
	public Accessors Type { get; private set; }

	public DomAccessorAttribute(Accessors type)
	{
		Type = type;
	}
}
