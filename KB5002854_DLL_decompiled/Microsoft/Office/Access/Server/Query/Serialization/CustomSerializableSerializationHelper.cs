using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CustomSerializableSerializationHelper : ContextSensitiveSerializationHelper
{
	private CustomSerializableSerializationHelper(Type type)
		: base(type)
	{
	}

	public static CustomSerializableSerializationHelper Create(Type type)
	{
		return new CustomSerializableSerializationHelper(type);
	}

	internal override object Create(CustomBinaryReader reader)
	{
		return FormatterServices.GetUninitializedObject(base.ObjectType);
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		((ICustomSerializable)graph).Deserialize(reader);
		return graph;
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		((ICustomSerializable)graph).Serialize(writer);
	}
}
