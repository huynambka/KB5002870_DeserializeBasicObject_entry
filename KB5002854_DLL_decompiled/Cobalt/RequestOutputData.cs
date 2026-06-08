using System;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class RequestOutputData : OutputData
{
	public abstract uint TypeId { get; }

	public RequestOutputData()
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

	public static RequestOutputData Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (RequestOutputData)TypeFactoryRegistry.CreateInstance(typeof(RequestOutputData), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public RequestOutputData(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}

	protected RequestOutputData(RequestOutputData source)
	{
	}

	public abstract void AddToRequestInRequestBatch(RequestBatch requestBatch, uint requestId);
}
