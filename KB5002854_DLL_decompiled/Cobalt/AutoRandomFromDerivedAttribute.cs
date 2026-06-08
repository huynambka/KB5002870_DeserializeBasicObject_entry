using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
public sealed class AutoRandomFromDerivedAttribute : Attribute
{
	public Type[] DerivedTypes { get; private set; }

	public AutoRandomFromDerivedAttribute(params Type[] derivedTypes)
	{
		DerivedTypes = derivedTypes;
	}
}
