using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestBatchOutput : ICobaltSerializable
{
	public List<RequestOutput> RequestOutputs { get; set; }

	public RequestBatchOptionCollectionOutput OptionCollectionOutput { get; set; }

	public RequestBatchOutput()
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
		if (RequestOutputs != null)
		{
			foreach (RequestOutput requestOutput in RequestOutputs)
			{
				requestOutput?.Serialize(writer, 1, 0);
			}
		}
		writer.WriteEndElement();
		if (OptionCollectionOutput != null)
		{
			OptionCollectionOutput.Serialize(writer, 2, 0);
		}
		writer.WriteEndElement();
	}

	public static RequestBatchOutput Deserialize(SerializationReader reader)
	{
		return new RequestBatchOutput(reader);
	}

	private RequestBatchOutput(SerializationReader reader)
	{
		reader.SkipRemainingItemGroups();
		RequestOutputs = new List<RequestOutput>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
			{
				List<RequestOutput> list = new List<RequestOutput>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						RequestOutput item = RequestOutput.Deserialize((BinarySerializationReader)serializationReader2);
						list.Add(item);
					}
				}
				RequestOutputs = list;
				break;
			}
			case 2:
				OptionCollectionOutput = RequestBatchOptionCollectionOutput.Deserialize((BinarySerializationReader)serializationReader);
				break;
			}
		}
	}

	public RequestBatchOutput(RequestBatch requestBatch)
	{
		RequestOutputs = requestBatch.Requests.Select((Request x) => new RequestOutput(x)).ToList();
		OptionCollectionOutput = new RequestBatchOptionCollectionOutput(requestBatch.RequestBatchOptions);
	}

	public void ApplyToRequestBatch(RequestBatch requestBatch)
	{
		foreach (RequestOutput item in RequestOutputs ?? Enumerable.Empty<RequestOutput>())
		{
			item.ApplyToRequestBatch(requestBatch);
		}
		requestBatch.RequestBatchOptions.ApplyOutput(OptionCollectionOutput);
	}
}
