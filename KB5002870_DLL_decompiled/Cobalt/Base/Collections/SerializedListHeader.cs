using System;
using Cobalt.Serialization;

namespace Cobalt.Base.Collections;

public class SerializedListHeader : ICobaltSerializable
{
	public uint EntrySize { get; set; }

	public uint ItemCount { get; set; }

	public SerializedListHeader()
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
			num += UInt32BinarySerializer.GetBinarySerializedSize(EntrySize);
			num += UInt32BinarySerializer.GetBinarySerializedSize(ItemCount);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, EntrySize);
			UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ItemCount);
			writer.WriteEndElement();
		}
	}

	public static SerializedListHeader Deserialize(SerializationReader reader)
	{
		return new SerializedListHeader(reader);
	}

	private SerializedListHeader(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				EntrySize = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					ItemCount = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
