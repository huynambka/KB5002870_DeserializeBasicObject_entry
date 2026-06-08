using System;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class StreamStorageConfigElement : ICobaltSerializable
{
	public ulong Version { get; set; }

	public ulong FlushGenerationNumber { get; set; }

	public StreamStorageConfigElement()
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(Version);
			num += UInt64BinarySerializer.GetBinarySerializedSize(FlushGenerationNumber);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, Version);
			UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, FlushGenerationNumber);
			writer.WriteEndElement();
		}
	}

	public static StreamStorageConfigElement Deserialize(SerializationReader reader)
	{
		return new StreamStorageConfigElement(reader);
	}

	private StreamStorageConfigElement(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Version = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					FlushGenerationNumber = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
