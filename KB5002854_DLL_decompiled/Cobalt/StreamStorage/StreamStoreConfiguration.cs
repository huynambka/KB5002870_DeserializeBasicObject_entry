using System;
using Cobalt.Serialization;

namespace Cobalt.StreamStorage;

public class StreamStoreConfiguration : ICobaltSerializable, ICloneable
{
	public bool DisableReads { get; set; }

	public bool DisableWrites { get; set; }

	public StreamStoreConfiguration()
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
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			binarySerializationWriter.BinaryWriter.Write(b);
			writer.WriteEndElement();
		}
	}

	public static StreamStoreConfiguration Deserialize(SerializationReader reader)
	{
		return new StreamStoreConfiguration(reader);
	}

	private StreamStoreConfiguration(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				byte b = binaryItemGroupReader.BinaryReader.ReadByte();
				DisableReads = (b & 1) > 0;
				DisableWrites = (b & 2) > 0;
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}

	protected StreamStoreConfiguration(StreamStoreConfiguration source)
	{
		DisableReads = source.DisableReads;
		DisableWrites = source.DisableWrites;
	}

	public virtual object Clone()
	{
		return new StreamStoreConfiguration(this);
	}
}
