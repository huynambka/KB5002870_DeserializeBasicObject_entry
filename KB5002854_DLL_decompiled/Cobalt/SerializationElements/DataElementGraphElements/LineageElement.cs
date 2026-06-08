using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphElements;

public class LineageElement : SerializationElementManual
{
	public byte[] UniqueGenerationIds { get; set; }

	public ulong LineagePositionOfFirst { get; set; }

	public static LineageElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		LineageElement lineageElement = new LineageElement();
		lineageElement.ReadFromReader(new BinarySerializationReader(reader));
		return lineageElement;
	}

	public static LineageElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		LineageElement lineageElement = new LineageElement();
		lineageElement.ReadFromReader(binarySerializationReader);
		return lineageElement;
	}

	public static LineageElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		LineageElement lineageElement = new LineageElement();
		lineageElement.ReadFromReader(binarySerializationReader);
		return lineageElement;
	}

	public static LineageElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		LineageElement lineageElement = new LineageElement();
		lineageElement.ReadFromReader(binarySerializationReader);
		return lineageElement;
	}

	public static LineageElement Deserialize(SerializationReader reader)
	{
		LineageElement lineageElement = new LineageElement();
		lineageElement.ReadFromReader(reader);
		return lineageElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			UniqueGenerationIds = ByteArrayBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				LineagePositionOfFirst = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, UniqueGenerationIds);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LineagePositionOfFirst);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(UniqueGenerationIds);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(LineagePositionOfFirst);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
