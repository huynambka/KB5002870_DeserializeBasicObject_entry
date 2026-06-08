using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.OpcSchema.InternalRelationship;

public class InternalRelationshipSerializationElement : SerializationElementManual
{
	public string Id { get; set; }

	public string RelationshipType { get; set; }

	public static InternalRelationshipSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		InternalRelationshipSerializationElement internalRelationshipSerializationElement = new InternalRelationshipSerializationElement();
		internalRelationshipSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return internalRelationshipSerializationElement;
	}

	public static InternalRelationshipSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		InternalRelationshipSerializationElement internalRelationshipSerializationElement = new InternalRelationshipSerializationElement();
		internalRelationshipSerializationElement.ReadFromReader(binarySerializationReader);
		return internalRelationshipSerializationElement;
	}

	public static InternalRelationshipSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		InternalRelationshipSerializationElement internalRelationshipSerializationElement = new InternalRelationshipSerializationElement();
		internalRelationshipSerializationElement.ReadFromReader(binarySerializationReader);
		return internalRelationshipSerializationElement;
	}

	public static InternalRelationshipSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		InternalRelationshipSerializationElement internalRelationshipSerializationElement = new InternalRelationshipSerializationElement();
		internalRelationshipSerializationElement.ReadFromReader(binarySerializationReader);
		return internalRelationshipSerializationElement;
	}

	public static InternalRelationshipSerializationElement Deserialize(SerializationReader reader)
	{
		InternalRelationshipSerializationElement internalRelationshipSerializationElement = new InternalRelationshipSerializationElement();
		internalRelationshipSerializationElement.ReadFromReader(reader);
		return internalRelationshipSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Id = StringBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				RelationshipType = StringBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Id);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, RelationshipType);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(Id);
				return num + StringBinarySerializer.GetBinarySerializedSize(RelationshipType);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
