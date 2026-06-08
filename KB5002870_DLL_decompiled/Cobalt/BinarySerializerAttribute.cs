using System;

namespace Cobalt;

[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
public sealed class BinarySerializerAttribute : Attribute
{
	public Type Type { get; private set; }

	public BinarySerializerAttribute(Type type)
	{
		Type = type;
	}
}
