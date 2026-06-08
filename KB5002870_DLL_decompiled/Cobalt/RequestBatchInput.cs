using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestBatchInput : ICobaltSerializable
{
	public List<RequestInput> RequestInputs { get; set; }

	public RequestBatchOptionCollectionInput OptionCollectionInput { get; set; }

	public RequestBatchInput()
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
		if (RequestInputs != null)
		{
			foreach (RequestInput requestInput in RequestInputs)
			{
				requestInput?.Serialize(writer, 1, 0);
			}
		}
		writer.WriteEndElement();
		if (OptionCollectionInput != null)
		{
			OptionCollectionInput.Serialize(writer, 2, 0);
		}
		writer.WriteEndElement();
	}

	public static RequestBatchInput Deserialize(SerializationReader reader)
	{
		return new RequestBatchInput(reader);
	}

	private RequestBatchInput(SerializationReader reader)
	{
		reader.SkipRemainingItemGroups();
		RequestInputs = new List<RequestInput>();
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
			{
				List<RequestInput> list = new List<RequestInput>();
				serializationReader.SkipRemainingItemGroups();
				SerializationReader serializationReader2;
				while ((serializationReader2 = serializationReader.ReadNextChild()) != null)
				{
					if (serializationReader2.ElementId == 1)
					{
						RequestInput item = RequestInput.Deserialize((BinarySerializationReader)serializationReader2);
						list.Add(item);
					}
				}
				RequestInputs = list;
				break;
			}
			case 2:
				OptionCollectionInput = RequestBatchOptionCollectionInput.Deserialize((BinarySerializationReader)serializationReader);
				break;
			}
		}
	}

	public RequestBatchInput(RequestBatch requestBatch)
	{
		RequestInputs = requestBatch.Requests.Select((Request x) => new RequestInput(x)).ToList();
		OptionCollectionInput = new RequestBatchOptionCollectionInput(requestBatch.RequestBatchOptions);
	}

	public void ApplyToRequestBatch(RequestBatch requestBatch)
	{
		foreach (RequestInput item in RequestInputs ?? Enumerable.Empty<RequestInput>())
		{
			item.ApplyToRequestBatch(requestBatch);
		}
		foreach (RequestInput item2 in RequestInputs ?? Enumerable.Empty<RequestInput>())
		{
			item2.ApplyDependencies(requestBatch);
		}
		requestBatch.RequestBatchOptions.ApplyInput(OptionCollectionInput);
	}
}
