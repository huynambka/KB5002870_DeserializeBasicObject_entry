using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestBatchOptionCollectionInput : ICobaltSerializable
{
	public List<RequestBatchOptionInputData> Inputs { get; set; }

	public RequestBatchOptionCollectionInput()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		writer.WriteBeginElement(1);
		if (Inputs != null)
		{
			foreach (RequestBatchOptionInputData input in Inputs)
			{
				input?.Serialize(writer, 1, 0);
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static RequestBatchOptionCollectionInput Deserialize(SerializationReader reader)
	{
		return new RequestBatchOptionCollectionInput(reader);
	}

	private RequestBatchOptionCollectionInput(SerializationReader reader)
	{
		reader.SkipRemainingItemGroups();
		Inputs = new List<RequestBatchOptionInputData>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 1)
			{
				continue;
			}
			List<RequestBatchOptionInputData> list = new List<RequestBatchOptionInputData>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					RequestBatchOptionInputData item = RequestBatchOptionInputData.Deserialize((BinarySerializationReader)serializationReader2);
					list.Add(item);
				}
			}
			Inputs = list;
		}
	}

	public RequestBatchOptionCollectionInput(RequestBatchOptionCollection optionCollection)
	{
		Inputs = (from x in optionCollection.TheOptions
			where x.InputObject is RequestBatchOptionInputData
			select (RequestBatchOptionInputData)x.InputObject).ToList();
	}

	public void ApplyInput(RequestBatchOptionCollection optionCollection)
	{
		foreach (RequestBatchOptionInputData input in Inputs)
		{
			input.AddToOptionCollection(optionCollection);
		}
	}
}
