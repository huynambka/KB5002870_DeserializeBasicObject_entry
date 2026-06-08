using System;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class RequestOptionInputData : InputData
{
	public abstract uint TypeId { get; }

	public RequestOptionInputData()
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

	public static RequestOptionInputData Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (RequestOptionInputData)TypeFactoryRegistry.CreateInstance(typeof(RequestOptionInputData), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public RequestOptionInputData(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}

	protected RequestOptionInputData(RequestOptionInputData source)
	{
	}

	public abstract void AddToOptionCollection(RequestOptionCollection optionCollection);
}
