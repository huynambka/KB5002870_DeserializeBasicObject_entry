using System;
using Cobalt.Serialization;

namespace Cobalt;

public class RequestBatchInputDependency : ICobaltSerializable
{
	public ulong RequestIdDependentOn { get; private set; }

	public Error ResultTrigger { get; private set; }

	public bool TriggerOnErrorIsFound { get; private set; }

	public RequestBatchInputDependency()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		byte b = 0;
		checked
		{
			b = (byte)(b | (TriggerOnErrorIsFound ? 1 : 0));
			ulong num = 0uL;
			num += UInt64BinarySerializer.GetBinarySerializedSize(RequestIdDependentOn);
			num++;
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, RequestIdDependentOn);
			binarySerializationWriter.BinaryWriter.Write(b);
			if (ResultTrigger != null)
			{
				ResultTrigger.Serialize(writer, 2);
			}
			writer.WriteEndElement();
		}
	}

	public static RequestBatchInputDependency Deserialize(SerializationReader reader)
	{
		return new RequestBatchInputDependency(reader);
	}

	private RequestBatchInputDependency(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				RequestIdDependentOn = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					byte b = binaryItemGroupReader.BinaryReader.ReadByte();
					TriggerOnErrorIsFound = (b & 1) > 0;
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 2)
			{
				ResultTrigger = Error.Deserialize((BinarySerializationReader)serializationReader);
			}
		}
	}

	public RequestBatchInputDependency(RequestDependency requestDependency)
	{
		RequestIdDependentOn = requestDependency.DependentOn.RequestId;
		ResultTrigger = requestDependency.ResultTrigger;
		TriggerOnErrorIsFound = requestDependency.TriggerOnErrorIsFound;
	}
}
