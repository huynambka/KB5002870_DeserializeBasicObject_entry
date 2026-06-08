using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestBatchOptionCollectionOutput : ICobaltSerializable
{
	public List<RequestBatchOptionOutputData> Outputs { get; set; }

	public RequestBatchOptionCollectionOutput()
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
			foreach (RequestBatchOptionOutputData output in Outputs)
			{
				output?.Serialize(writer, 1, 0);
			}
		}
		writer.WriteEndElement();
		writer.WriteEndElement();
	}

	public static RequestBatchOptionCollectionOutput Deserialize(SerializationReader reader)
	{
		return new RequestBatchOptionCollectionOutput(reader);
	}

	private RequestBatchOptionCollectionOutput(SerializationReader reader)
	{
		reader.SkipRemainingItemGroups();
		Outputs = new List<RequestBatchOptionOutputData>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId != 1)
			{
				continue;
			}
			List<RequestBatchOptionOutputData> list = new List<RequestBatchOptionOutputData>();
			serializationReader.SkipRemainingItemGroups();
			SerializationReader serializationReader2;
			while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
			{
				if (serializationReader2.ElementId == 1)
				{
					RequestBatchOptionOutputData item = RequestBatchOptionOutputData.Deserialize((BinarySerializationReader)serializationReader2);
					list.Add(item);
				}
			}
			Outputs = list;
		}
	}

	public RequestBatchOptionCollectionOutput(RequestBatchOptionCollection optionCollection)
	{
		Outputs = (from x in optionCollection.TheOptions
			where x.OutputObject is RequestBatchOptionOutputData
			select (RequestBatchOptionOutputData)x.OutputObject).ToList();
	}

	public void ApplyOutput(RequestBatchOptionCollection optionCollection)
	{
		foreach (RequestBatchOptionOutputData output in Outputs)
		{
			output.AddToOptionCollection(optionCollection);
		}
	}
}
