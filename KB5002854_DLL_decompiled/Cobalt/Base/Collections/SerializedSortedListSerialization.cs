using System;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.Base.Collections;

public class SerializedSortedListSerialization : ICobaltSerializable
{
	public Atom Keys { get; set; }

	public Atom Values { get; set; }

	public SerializedSortedListSerialization()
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
			num += Atom.GetBinarySerializedSize(Keys);
			num += Atom.GetBinarySerializedSize(Values);
			binarySerializationWriter.WriteBeginItemGroup(0, num);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Keys);
			Atom.WriteToBinary(binarySerializationWriter.BinaryWriter, Values);
			writer.WriteEndElement();
		}
	}

	public static SerializedSortedListSerialization Deserialize(SerializationReader reader)
	{
		return new SerializedSortedListSerialization(reader);
	}

	private SerializedSortedListSerialization(SerializationReader reader)
	{
		BinaryItemGroupReader binaryItemGroupReader;
		while ((binaryItemGroupReader = (BinaryItemGroupReader)reader.ReadNextItemGroup()) != null)
		{
			int itemGroupId = binaryItemGroupReader.ItemGroupId;
			if (itemGroupId == 0 && binaryItemGroupReader.MoreItems)
			{
				Keys = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				if (binaryItemGroupReader.MoreItems)
				{
					Values = Atom.ReadFromBinary(binaryItemGroupReader.BinaryReader);
				}
			}
			binaryItemGroupReader.EnsureFinished();
		}
	}
}
