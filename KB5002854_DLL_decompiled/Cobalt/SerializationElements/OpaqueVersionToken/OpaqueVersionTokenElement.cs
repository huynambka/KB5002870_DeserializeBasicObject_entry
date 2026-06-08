using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.OpaqueVersionToken;

public class OpaqueVersionTokenElement : SerializationElementManual
{
	public Atom Data { get; set; }

	public static OpaqueVersionTokenElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		OpaqueVersionTokenElement opaqueVersionTokenElement = new OpaqueVersionTokenElement();
		opaqueVersionTokenElement.ReadFromReader(new BinarySerializationReader(reader));
		return opaqueVersionTokenElement;
	}

	public static OpaqueVersionTokenElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OpaqueVersionTokenElement opaqueVersionTokenElement = new OpaqueVersionTokenElement();
		opaqueVersionTokenElement.ReadFromReader(binarySerializationReader);
		return opaqueVersionTokenElement;
	}

	public static OpaqueVersionTokenElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OpaqueVersionTokenElement opaqueVersionTokenElement = new OpaqueVersionTokenElement();
		opaqueVersionTokenElement.ReadFromReader(binarySerializationReader);
		return opaqueVersionTokenElement;
	}

	public static OpaqueVersionTokenElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OpaqueVersionTokenElement opaqueVersionTokenElement = new OpaqueVersionTokenElement();
		opaqueVersionTokenElement.ReadFromReader(binarySerializationReader);
		return opaqueVersionTokenElement;
	}

	public static OpaqueVersionTokenElement Deserialize(SerializationReader reader)
	{
		OpaqueVersionTokenElement opaqueVersionTokenElement = new OpaqueVersionTokenElement();
		opaqueVersionTokenElement.ReadFromReader(reader);
		return opaqueVersionTokenElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Data = Atom.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Data);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Atom.GetBinarySerializedSize(Data));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
