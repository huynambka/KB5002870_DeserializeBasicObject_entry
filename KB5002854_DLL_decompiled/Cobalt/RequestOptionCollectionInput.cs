using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestOptionCollectionInput : ICobaltSerializable
{
	public List<RequestOptionInputData> Inputs { get; set; }

	public RequestOptionCollectionInput()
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
			foreach (RequestOptionInputData input in Inputs)
			{
				input?.Serialize(writer, 1, 0);
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static RequestOptionCollectionInput Deserialize(SerializationReader reader)
	{
		return new RequestOptionCollectionInput(reader);
	}

	private RequestOptionCollectionInput(SerializationReader reader)
	{
		reader.SkipRemainingItemGroups();
		Inputs = new List<RequestOptionInputData>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 1)
			{
				continue;
			}
			List<RequestOptionInputData> list = new List<RequestOptionInputData>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					RequestOptionInputData item = RequestOptionInputData.Deserialize((BinarySerializationReader)serializationReader2);
					list.Add(item);
				}
			}
			Inputs = list;
		}
	}

	public RequestOptionCollectionInput(RequestOptionCollection optionCollection)
	{
		Inputs = (from x in optionCollection.TheOptions
			where x.InputObject is RequestOptionInputData
			select (RequestOptionInputData)x.InputObject).ToList();
	}

	public void ApplyInput(RequestOptionCollection optionCollection)
	{
		foreach (RequestOptionInputData input in Inputs)
		{
			input.AddToOptionCollection(optionCollection);
		}
	}
}
