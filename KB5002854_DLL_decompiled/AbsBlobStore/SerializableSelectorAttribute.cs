using System;

namespace AbsBlobStore;

[AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
public class SerializableSelectorAttribute : LookupableEnumAttribute
{
	public Type Type { get; private set; }

	public int ChildElementId { get; private set; }

	public SerializableSelectorAttribute(Type type, int childElementId)
	{
		Type = type;
		ChildElementId = childElementId;
	}

	public SerializableSelectorAttribute()
	{
	}

	public override object LookupValue()
	{
		return null;
	}
}
