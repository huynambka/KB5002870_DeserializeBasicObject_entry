using System;

namespace Microsoft.Office.Access.Server.Query.Serialization;

internal sealed class CustomSerializableSerializationHelperStub : ContextSensitiveSerializationHelper
{
	internal CustomSerializableSerializationHelperStub()
		: base(typeof(CustomSerializableSerializationHelperStub))
	{
	}

	internal override object Create(CustomBinaryReader reader)
	{
		throw new NotSupportedException();
	}

	public override void Write(CustomBinaryWriter writer, object graph)
	{
		if (!writer.Mapper.UniqueIdFromType(graph.GetType(), out var id))
		{
			throw new InvalidOperationException("Invalid serializable type");
		}
		writer.Write(id);
		CustomSerializableSerializationHelper customSerializableSerializationHelper = CustomSerializableSerializationHelper.Create(graph.GetType());
		customSerializableSerializationHelper.Write(writer, graph);
	}

	public override object Read(CustomBinaryReader reader)
	{
		short id = reader.ReadInt16();
		if (!reader.Mapper.TypeFromUniqueId(id, out var type))
		{
			throw new InvalidOperationException("Invalid type in the stream");
		}
		CustomSerializableSerializationHelper customSerializableSerializationHelper = CustomSerializableSerializationHelper.Create(type);
		return customSerializableSerializationHelper.Read(reader);
	}

	internal override object ReadDirect(CustomBinaryReader reader, object graph)
	{
		throw new NotSupportedException();
	}

	internal override void WriteDirect(CustomBinaryWriter writer, object graph)
	{
		throw new NotSupportedException();
	}
}
