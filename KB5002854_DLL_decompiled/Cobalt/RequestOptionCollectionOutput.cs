using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestOptionCollectionOutput : ICobaltSerializable
{
	public List<RequestOptionOutputData> Outputs { get; set; }

	public RequestOptionCollectionOutput()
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
		if (Outputs != null)
		{
			foreach (RequestOptionOutputData output in Outputs)
			{
				output?.Serialize(writer, 1, 0);
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static RequestOptionCollectionOutput Deserialize(SerializationReader reader)
	{
		return new RequestOptionCollectionOutput(reader);
	}

	private RequestOptionCollectionOutput(SerializationReader reader)
	{
		reader.SkipRemainingItemGroups();
		Outputs = new List<RequestOptionOutputData>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 1)
			{
				continue;
			}
			List<RequestOptionOutputData> list = new List<RequestOptionOutputData>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					RequestOptionOutputData item = RequestOptionOutputData.Deserialize((BinarySerializationReader)serializationReader2);
					list.Add(item);
				}
			}
			Outputs = list;
		}
	}

	public RequestOptionCollectionOutput(RequestOptionCollection optionCollection)
	{
		Outputs = (from x in optionCollection.TheOptions
			where x.OutputObject is RequestOptionOutputData
			select (RequestOptionOutputData)x.OutputObject).ToList();
	}

	public void ApplyOutput(RequestOptionCollection optionCollection)
	{
		foreach (RequestOptionOutputData output in Outputs)
		{
			output.AddToOptionCollection(optionCollection);
		}
	}
}
