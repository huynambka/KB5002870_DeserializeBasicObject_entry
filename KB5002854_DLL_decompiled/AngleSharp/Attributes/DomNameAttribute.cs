using System;

namespace AngleSharp.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Method | AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Event | AttributeTargets.Interface | AttributeTargets.Delegate, AllowMultiple = true, Inherited = false)]
public sealed class DomNameAttribute : Attribute
{
	public string OfficialName { get; private set; }

	public DomNameAttribute(string officialName)
	{
		OfficialName = officialName;
	}
}
