using System;
using Cobalt.Serialization;

namespace Cobalt;

public class LogParams : ICobaltSerializable
{
	public ComponentId Tag { get; private set; }

	public Log.Level Level { get; private set; }

	public uint TagId { get; private set; }

	public Log.LogFlags Flags { get; private set; }

	public LogParams(ComponentId tag, Log.Level level, uint tagId = 0u, Log.LogFlags flags = Log.LogFlags.Nil)
	{
		Tag = tag;
		Level = level;
		TagId = tagId;
		Flags = flags;
	}

	public LogParams(ComponentId tag, Log.Level level, Log.LogFlags flags)
	{
		Tag = tag;
		Level = level;
		TagId = 0u;
		Flags = flags;
	}

	public LogParams()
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Tag));
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Level));
			num += UInt32BinarySerializer.GetBinarySerializedSize(TagId);
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)Flags));
			binarySerializationWriter.WriteBeginItemGroup(0, num);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Tag);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Level);
		UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, TagId);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)Flags);
		writer.WriteEndElement();
	}

	public static LogParams Deserialize(SerializationReader reader)
	{
		return new LogParams(reader);
	}

	private LogParams(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				Tag = (ComponentId)checked((uint)num);
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					Level = (Log.Level)checked((uint)num2);
					if (binaryItemGroupReader.MoreItems)
					{
						TagId = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							ulong num3 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
							Flags = (Log.LogFlags)checked((uint)num3);
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
