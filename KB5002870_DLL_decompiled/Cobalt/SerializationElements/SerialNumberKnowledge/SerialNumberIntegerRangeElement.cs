using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.SerialNumberKnowledge;

public class SerialNumberIntegerRangeElement : SerializationElementManual
{
	public Range IntegerRange { get; set; }

	public static SerialNumberIntegerRangeElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		SerialNumberIntegerRangeElement serialNumberIntegerRangeElement = new SerialNumberIntegerRangeElement();
		serialNumberIntegerRangeElement.ReadFromReader(new BinarySerializationReader(reader));
		return serialNumberIntegerRangeElement;
	}

	public static SerialNumberIntegerRangeElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerialNumberIntegerRangeElement serialNumberIntegerRangeElement = new SerialNumberIntegerRangeElement();
		serialNumberIntegerRangeElement.ReadFromReader(binarySerializationReader);
		return serialNumberIntegerRangeElement;
	}

	public static SerialNumberIntegerRangeElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerialNumberIntegerRangeElement serialNumberIntegerRangeElement = new SerialNumberIntegerRangeElement();
		serialNumberIntegerRangeElement.ReadFromReader(binarySerializationReader);
		return serialNumberIntegerRangeElement;
	}

	public static SerialNumberIntegerRangeElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerialNumberIntegerRangeElement serialNumberIntegerRangeElement = new SerialNumberIntegerRangeElement();
		serialNumberIntegerRangeElement.ReadFromReader(binarySerializationReader);
		return serialNumberIntegerRangeElement;
	}

	public static SerialNumberIntegerRangeElement Deserialize(SerializationReader reader)
	{
		SerialNumberIntegerRangeElement serialNumberIntegerRangeElement = new SerialNumberIntegerRangeElement();
		serialNumberIntegerRangeElement.ReadFromReader(reader);
		return serialNumberIntegerRangeElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			IntegerRange = Range.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		Range.WriteToBinary(binaryWriter.BinaryWriter, IntegerRange);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Range.GetBinarySerializedSize(IntegerRange));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
