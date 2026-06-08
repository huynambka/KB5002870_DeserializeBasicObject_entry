using System;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class RequestBatchOptionInputData : InputData
{
	public abstract uint TypeId { get; }

	public RequestBatchOptionInputData()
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

	public static RequestBatchOptionInputData Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (RequestBatchOptionInputData)TypeFactoryRegistry.CreateInstance(typeof(RequestBatchOptionInputData), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public RequestBatchOptionInputData(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}

	protected RequestBatchOptionInputData(RequestBatchOptionInputData source)
	{
	}

	public abstract void AddToOptionCollection(RequestBatchOptionCollection optionCollection);
}
