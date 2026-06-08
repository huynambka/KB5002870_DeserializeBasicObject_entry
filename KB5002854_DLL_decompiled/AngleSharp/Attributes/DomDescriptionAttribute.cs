using System;

namespace AngleSharp.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = true, Inherited = false)]
public sealed class DomDescriptionAttribute : Attribute
{
	public string Description { get; private set; }

	public DomDescriptionAttribute(string description)
	{
		Description = description;
	}
}
