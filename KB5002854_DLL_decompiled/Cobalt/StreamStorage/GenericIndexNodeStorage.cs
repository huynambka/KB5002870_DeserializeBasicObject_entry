using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class GenericIndexNodeStorage : ICobaltSerializable
{
	public Dictionary<DataElementId, BinaryId> Streams { get; set; }

	public GenericIndexNodeStorage()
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
			if (Streams != null)
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize((uint)Streams.Count);
				foreach (KeyValuePair<DataElementId, BinaryId> stream in Streams)
				{
					num += DataElementId.GetBinarySerializedSize(stream.Key);
					num += BinaryId.GetBinarySerializedSize(stream.Value);
				}
			}
			else
			{
				num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
			}
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			if (Streams != null)
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (uint)Streams.Count);
				foreach (KeyValuePair<DataElementId, BinaryId> stream2 in Streams)
				{
					DataElementId.WriteToBinary(binarySerializationWriter.BinaryWriter, stream2.Key);
					BinaryId.WriteToBinary(binarySerializationWriter.BinaryWriter, stream2.Value);
				}
			}
			else
			{
				UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, 0uL);
			}
			writer.WriteEndElement();
		}
	}

	public static GenericIndexNodeStorage Deserialize(SerializationReader reader)
	{
		return new GenericIndexNodeStorage(reader);
	}

	private GenericIndexNodeStorage(SerializationReader reader)
	{
		checked
		{
			BinaryItemGroupReader binaryItemGroupReader;
			while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
			{
				int itemGroupId = binaryItemGroupReader.ItemGroupId;
				if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Streams = new Dictionary<DataElementId, BinaryId>((int)num);
					for (ulong num2 = 0uL; num2 < num; num2++)
					{
						DataElementId key = DataElementId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						BinaryId value = BinaryId.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						Streams.Add(key, value);
					}
				}
				binaryItemGroupReader.EnsureFinished();
			}
		}
	}
}
