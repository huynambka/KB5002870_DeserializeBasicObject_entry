using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = false)]
public sealed class AutoRandomFromDerivedAttribute : Attribute
{
	public Type[] DerivedTypes { get; private set; }

	public AutoRandomFromDerivedAttribute(Type[] derivedTypes)
	{
		DerivedTypes = derivedTypes;
	}
}
