using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class RootIndexEntryElement : SerializationElementManual
{
	public DataElementId DataElementId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public static RootIndexEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RootIndexEntryElement rootIndexEntryElement = new RootIndexEntryElement();
		rootIndexEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return rootIndexEntryElement;
	}

	public static RootIndexEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootIndexEntryElement rootIndexEntryElement = new RootIndexEntryElement();
		rootIndexEntryElement.ReadFromReader(binarySerializationReader);
		return rootIndexEntryElement;
	}

	public static RootIndexEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootIndexEntryElement rootIndexEntryElement = new RootIndexEntryElement();
		rootIndexEntryElement.ReadFromReader(binarySerializationReader);
		return rootIndexEntryElement;
	}

	public static RootIndexEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RootIndexEntryElement rootIndexEntryElement = new RootIndexEntryElement();
		rootIndexEntryElement.ReadFromReader(binarySerializationReader);
		return rootIndexEntryElement;
	}

	public static RootIndexEntryElement Deserialize(SerializationReader reader)
	{
		RootIndexEntryElement rootIndexEntryElement = new RootIndexEntryElement();
		rootIndexEntryElement.ReadFromReader(reader);
		return rootIndexEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			DataElementId = DataElementId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				SerialNumber = SerialNumber.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, DataElementId);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumber);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(DataElementId);
				return num + SerialNumber.GetBinarySerializedSize(SerialNumber);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
