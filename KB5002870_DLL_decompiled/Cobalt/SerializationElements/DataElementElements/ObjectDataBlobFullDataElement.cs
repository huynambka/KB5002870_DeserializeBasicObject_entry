using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectDataBlobFullDataElement : SerializationElementManual
{
	public Atom Data { get; set; }

	public static ObjectDataBlobFullDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectDataBlobFullDataElement objectDataBlobFullDataElement = new ObjectDataBlobFullDataElement();
		objectDataBlobFullDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectDataBlobFullDataElement;
	}

	public static ObjectDataBlobFullDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFullDataElement objectDataBlobFullDataElement = new ObjectDataBlobFullDataElement();
		objectDataBlobFullDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFullDataElement;
	}

	public static ObjectDataBlobFullDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFullDataElement objectDataBlobFullDataElement = new ObjectDataBlobFullDataElement();
		objectDataBlobFullDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFullDataElement;
	}

	public static ObjectDataBlobFullDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFullDataElement objectDataBlobFullDataElement = new ObjectDataBlobFullDataElement();
		objectDataBlobFullDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFullDataElement;
	}

	public static ObjectDataBlobFullDataElement Deserialize(SerializationReader reader)
	{
		ObjectDataBlobFullDataElement objectDataBlobFullDataElement = new ObjectDataBlobFullDataElement();
		objectDataBlobFullDataElement.ReadFromReader(reader);
		return objectDataBlobFullDataElement;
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
