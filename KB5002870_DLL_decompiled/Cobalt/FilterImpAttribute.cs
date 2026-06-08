using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class FilterImpAttribute : Attribute
{
	public Type ImplementationClass { get; private set; }

	public FilterImpAttribute(Type implementationClass)
	{
		ImplementationClass = implementationClass;
	}
}
