using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.PluggableSchemaRootObjectNode;

public class ObjectSerializationElement : SerializationElementManual
{
	public ulong SchemaId { get; set; }

	public static ObjectSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(binarySerializationReader);
		return objectSerializationElement;
	}

	public static ObjectSerializationElement Deserialize(SerializationReader reader)
	{
		ObjectSerializationElement objectSerializationElement = new ObjectSerializationElement();
		objectSerializationElement.ReadFromReader(reader);
		return objectSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			SchemaId = UInt64BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SchemaId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(SchemaId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
