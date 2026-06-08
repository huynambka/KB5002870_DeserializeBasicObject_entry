using System;
using Cobalt.Serialization;

namespace Cobalt;

public abstract class RequestOptionOutputData : OutputData
{
	public abstract uint TypeId { get; }

	public RequestOptionOutputData()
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

	public static RequestOptionOutputData Deserialize(SerializationReader reader)
	{
		PolymorphicTypeSerializationReader polymorphicTypeSerializationReader = new PolymorphicTypeSerializationReader(reader);
		return (RequestOptionOutputData)TypeFactoryRegistry.CreateInstance(typeof(RequestOptionOutputData), polymorphicTypeSerializationReader.TypeId, polymorphicTypeSerializationReader);
	}

	public RequestOptionOutputData(PolymorphicTypeSerializationReader polyReader)
	{
		SerializationReader nextReader = polyReader.GetNextReader();
		nextReader.SkipRemainingItemGroups();
	}

	protected RequestOptionOutputData(RequestOptionOutputData source)
	{
	}

	public abstract void AddToOptionCollection(RequestOptionCollection optionCollection);
}
