using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.QueryTelemetry;

public class StsBouncerElement : SerializationElementManual
{
	public ulong BouncerAuthTime { get; set; }

	public static StsBouncerElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StsBouncerElement stsBouncerElement = new StsBouncerElement();
		stsBouncerElement.ReadFromReader(new BinarySerializationReader(reader));
		return stsBouncerElement;
	}

	public static StsBouncerElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StsBouncerElement stsBouncerElement = new StsBouncerElement();
		stsBouncerElement.ReadFromReader(binarySerializationReader);
		return stsBouncerElement;
	}

	public static StsBouncerElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StsBouncerElement stsBouncerElement = new StsBouncerElement();
		stsBouncerElement.ReadFromReader(binarySerializationReader);
		return stsBouncerElement;
	}

	public static StsBouncerElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StsBouncerElement stsBouncerElement = new StsBouncerElement();
		stsBouncerElement.ReadFromReader(binarySerializationReader);
		return stsBouncerElement;
	}

	public static StsBouncerElement Deserialize(SerializationReader reader)
	{
		StsBouncerElement stsBouncerElement = new StsBouncerElement();
		stsBouncerElement.ReadFromReader(reader);
		return stsBouncerElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			BouncerAuthTime = UInt64BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BouncerAuthTime);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(BouncerAuthTime));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
