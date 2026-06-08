using System;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.DataElementSync;

public class SimpleIndexNodeEdge : ICobaltSerializable
{
	public DataElementGraphNodeId TargetNodeId { get; set; }

	public BinaryId EdgeId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public SimpleIndexNodeEdge()
	{
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope)
	{
		writer.WriteBeginElement(idOfRootElement);
		if (!(writer is IBinarySerializationWriter binarySerializationWriter))
		{
			throw new NotSupportedException();
		}
		ulong num = 0uL;
		checked
		{
			num += DataElementGraphNodeId.GetBinarySerializedSize(TargetNodeId);
			num += BinaryId.GetBinarySerializedSize(EdgeId);
			num += SerialNumber.GetBinarySerializedSize(SerialNumber);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			DataElementGraphNodeId.WriteToBinary(binarySerializationWriter.BinaryWriter, TargetNodeId);
			BinaryId.WriteToBinary(binarySerializationWriter.BinaryWriter, EdgeId);
			SerialNumber.WriteToBinary(binarySerializationWriter.BinaryWriter, SerialNumber);
			writer.WriteEndElement();
		}
	}

	public static SimpleIndexNodeEdge Deserialize(SerializationReader reader)
	{
		return new SimpleIndexNodeEdge(reader);
	}

	private SimpleIndexNodeEdge(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				TargetNodeId = DataElementGraphNodeId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					EdgeId = BinaryId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					if (binaryItemGroupReader.MoreItems)
					{
						SerialNumber = SerialNumber.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
