using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements;

public class ExtendedCoherencyInfoElement : SerializationElementManual
{
	public ulong CreationBsn { get; set; }

	public static ExtendedCoherencyInfoElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ExtendedCoherencyInfoElement extendedCoherencyInfoElement = new ExtendedCoherencyInfoElement();
		extendedCoherencyInfoElement.ReadFromReader(new BinarySerializationReader(reader));
		return extendedCoherencyInfoElement;
	}

	public static ExtendedCoherencyInfoElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ExtendedCoherencyInfoElement extendedCoherencyInfoElement = new ExtendedCoherencyInfoElement();
		extendedCoherencyInfoElement.ReadFromReader(binarySerializationReader);
		return extendedCoherencyInfoElement;
	}

	public static ExtendedCoherencyInfoElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ExtendedCoherencyInfoElement extendedCoherencyInfoElement = new ExtendedCoherencyInfoElement();
		extendedCoherencyInfoElement.ReadFromReader(binarySerializationReader);
		return extendedCoherencyInfoElement;
	}

	public static ExtendedCoherencyInfoElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ExtendedCoherencyInfoElement extendedCoherencyInfoElement = new ExtendedCoherencyInfoElement();
		extendedCoherencyInfoElement.ReadFromReader(binarySerializationReader);
		return extendedCoherencyInfoElement;
	}

	public static ExtendedCoherencyInfoElement Deserialize(SerializationReader reader)
	{
		ExtendedCoherencyInfoElement extendedCoherencyInfoElement = new ExtendedCoherencyInfoElement();
		extendedCoherencyInfoElement.ReadFromReader(reader);
		return extendedCoherencyInfoElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			CreationBsn = UInt64BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CreationBsn);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(CreationBsn));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
