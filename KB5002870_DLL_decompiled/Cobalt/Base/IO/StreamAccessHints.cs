using System;
using Cobalt.Serialization;

namespace Cobalt.Base.IO;

public class StreamAccessHints : ICobaltSerializable, ICloneable
{
	public static readonly StreamAccessHints Default = new StreamAccessHints(StreamUpdateMode.Random, StreamReadMode.Random);

	public StreamUpdateMode UpdateModeHint { get; private set; }

	public StreamReadMode ReadModeHint { get; private set; }

	public Range ReadRange { get; private set; }

	public uint ReadLatencyPriority { get; private set; }

	public StreamAccessHints()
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
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)UpdateModeHint));
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)ReadModeHint));
			num += UInt32BinarySerializer.GetBinarySerializedSize(ReadLatencyPriority);
			num += Range.GetBinarySerializedSize(ReadRange);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)UpdateModeHint);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)ReadModeHint);
		UInt32BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, ReadLatencyPriority);
		Range.WriteToBinary(binarySerializationWriter.BinaryWriter, ReadRange);
		writer.WriteEndElement();
	}

	public static StreamAccessHints Deserialize(SerializationReader reader)
	{
		return new StreamAccessHints(reader);
	}

	private StreamAccessHints(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				UpdateModeHint = (StreamUpdateMode)checked((uint)num);
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num2 = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					ReadModeHint = (StreamReadMode)checked((uint)num2);
					if (binaryItemGroupReader.MoreItems)
					{
						ReadLatencyPriority = UInt32BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						if (binaryItemGroupReader.MoreItems)
						{
							ReadRange = Range.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						}
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected StreamAccessHints(StreamAccessHints source)
	{
		UpdateModeHint = source.UpdateModeHint;
		ReadModeHint = source.ReadModeHint;
		ReadLatencyPriority = source.ReadLatencyPriority;
		ReadRange = source.ReadRange;
	}

	public virtual object Clone()
	{
		return new StreamAccessHints(this);
	}

	public StreamAccessHints(StreamUpdateMode updateModeHint = StreamUpdateMode.Unknown, StreamReadMode readModeHint = StreamReadMode.Unknown, uint readLatencyPriority = uint.MaxValue, Range readRange = default(Range))
	{
		UpdateModeHint = updateModeHint;
		ReadModeHint = readModeHint;
		ReadLatencyPriority = readLatencyPriority;
		ReadRange = readRange;
	}
}
