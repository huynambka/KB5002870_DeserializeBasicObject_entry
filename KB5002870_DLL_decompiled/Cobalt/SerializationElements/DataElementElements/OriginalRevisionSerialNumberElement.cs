using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class OriginalRevisionSerialNumberElement : SerializationElementManual
{
	public SerialNumber SerialNumber { get; set; }

	public static OriginalRevisionSerialNumberElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		OriginalRevisionSerialNumberElement originalRevisionSerialNumberElement = new OriginalRevisionSerialNumberElement();
		originalRevisionSerialNumberElement.ReadFromReader(new BinarySerializationReader(reader));
		return originalRevisionSerialNumberElement;
	}

	public static OriginalRevisionSerialNumberElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OriginalRevisionSerialNumberElement originalRevisionSerialNumberElement = new OriginalRevisionSerialNumberElement();
		originalRevisionSerialNumberElement.ReadFromReader(binarySerializationReader);
		return originalRevisionSerialNumberElement;
	}

	public static OriginalRevisionSerialNumberElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OriginalRevisionSerialNumberElement originalRevisionSerialNumberElement = new OriginalRevisionSerialNumberElement();
		originalRevisionSerialNumberElement.ReadFromReader(binarySerializationReader);
		return originalRevisionSerialNumberElement;
	}

	public static OriginalRevisionSerialNumberElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OriginalRevisionSerialNumberElement originalRevisionSerialNumberElement = new OriginalRevisionSerialNumberElement();
		originalRevisionSerialNumberElement.ReadFromReader(binarySerializationReader);
		return originalRevisionSerialNumberElement;
	}

	public static OriginalRevisionSerialNumberElement Deserialize(SerializationReader reader)
	{
		OriginalRevisionSerialNumberElement originalRevisionSerialNumberElement = new OriginalRevisionSerialNumberElement();
		originalRevisionSerialNumberElement.ReadFromReader(reader);
		return originalRevisionSerialNumberElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			SerialNumber = SerialNumber.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumber);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + SerialNumber.GetBinarySerializedSize(SerialNumber));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
