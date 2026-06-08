using System;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class RequestBatchOptionOutputData : OutputData
{
	public abstract uint TypeId { get; }

	public RequestBatchOptionOutputData()
	{
	}

	public override void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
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

	public static RequestBatchOptionOutputData Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (RequestBatchOptionOutputData)TypeFactoryRegistry.CreateInstance(typeof(RequestBatchOptionOutputData), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public RequestBatchOptionOutputData(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}

	protected RequestBatchOptionOutputData(RequestBatchOptionOutputData source)
	{
	}

	public abstract void AddToOptionCollection(RequestBatchOptionCollection optionCollection);
}
