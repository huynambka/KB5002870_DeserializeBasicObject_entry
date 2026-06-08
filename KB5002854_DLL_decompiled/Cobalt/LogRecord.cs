using System;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class LogRecord : ICobaltSerializable
{
	public abstract uint TypeId { get; }

	public LogRecord()
	{
	}

	public virtual void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		PolymorphicTypeSerializationWriter polymorphicTypeSerializationWriter = new PolymorphicTypeSerializationWriter((IBinarySerializationWriter)writer, idOfRootElement, TypeId);
		Serialize(polymorphicTypeSerializationWriter);
		polymorphicTypeSerializationWriter.Finish();
	}

	protected virtual void Serialize(PolymorphicTypeSerializationWriter polyWriter)
	{
		PolymorphicTypeSerializationWriter.OurWriter writer = polyWriter.GetWriter();
		IBinarySerializationWriter binarySerializationWriter = writer;
		if (binarySerializationWriter == null)
		{
			throw new NotSupportedException();
		}
		writer.Finish();
	}

	public static LogRecord Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (LogRecord)TypeFactoryRegistry.CreateInstance(typeof(LogRecord), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public LogRecord(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}
}
