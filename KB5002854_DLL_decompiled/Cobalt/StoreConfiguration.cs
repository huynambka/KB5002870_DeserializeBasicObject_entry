using System;
using Cobalt.Serialization;

namespace Cobalt;

public class StoreConfiguration : ICobaltSerializable, ICloneable
{
	public bool DisableReads { get; set; }

	public bool DisableWrites { get; set; }

	public BlackBoxVerbosity BlackBoxVerbosity { get; set; }

	public ulong BlackBoxLength { get; set; }

	public StoreConfiguration()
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
			b = (byte)(b | (DisableReads ? 1 : 0));
			b = (byte)(b | (DisableWrites ? 2 : 0));
			ulong num = 0uL;
			num++;
			num += UInt64BinarySerializer.GetBinarySerializedSize(unchecked((ulong)BlackBoxVerbosity));
			num += UInt64BinarySerializer.GetBinarySerializedSize(BlackBoxLength);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			binarySerializationWriter.BinaryWriter.Write(b);
		}
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, (ulong)BlackBoxVerbosity);
		UInt64BinarySerializer.WriteToBinary(binarySerializationWriter.BinaryWriter, BlackBoxLength);
		writer.WriteEndElement();
	}

	public static StoreConfiguration Deserialize(SerializationReader reader)
	{
		return new StoreConfiguration(reader);
	}

	private StoreConfiguration(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				byte b = binaryItemGroupReader.BinaryReader.ReadByte();
				if (binaryItemGroupReader.MoreItems)
				{
					ulong num = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
					BlackBoxVerbosity = (BlackBoxVerbosity)checked((uint)num);
					if (binaryItemGroupReader.MoreItems)
					{
						BlackBoxLength = UInt64BinarySerializer.ReadFromBinary(binaryItemGroupReader.BinaryReader);
						DisableReads = (b & 1) > 0;
						DisableWrites = (b & 2) > 0;
					}
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected StoreConfiguration(StoreConfiguration source)
	{
		DisableReads = source.DisableReads;
		DisableWrites = source.DisableWrites;
		BlackBoxVerbosity = source.BlackBoxVerbosity;
		BlackBoxLength = source.BlackBoxLength;
	}

	public virtual object Clone()
	{
		return new StoreConfiguration(this);
	}
}
