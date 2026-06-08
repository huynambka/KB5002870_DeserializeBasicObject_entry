using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public sealed class SerializationChildAttribute : Attribute
{
	public int ChildElementId { get; private set; }

	public SerializationChildAttribute(int childElementId)
	{
		ChildElementId = childElementId;
	}
}
