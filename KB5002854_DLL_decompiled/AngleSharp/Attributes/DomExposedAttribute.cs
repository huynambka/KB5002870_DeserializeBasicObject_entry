using System;

namespace AngleSharp.Attributes;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface, AllowMultiple = true, Inherited = false)]
public sealed class DomExposedAttribute : Attribute
{
	public string Target { get; private set; }

	public DomExposedAttribute(string target)
	{
		Target = target;
	}
}
