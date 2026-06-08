using System;

namespace Cobalt.Serialization;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Interface)]
public sealed class BinarySerializerForThisTypeAttribute : Attribute
{
	public Type BinarySerializerType { get; private set; }

	public BinarySerializerForThisTypeAttribute(Type binarySerializerType)
	{
		BinarySerializerType = binarySerializerType;
	}
}
