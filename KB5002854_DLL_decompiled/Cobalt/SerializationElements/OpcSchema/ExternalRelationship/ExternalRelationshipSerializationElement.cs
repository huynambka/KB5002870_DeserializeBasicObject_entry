using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.OpcSchema.ExternalRelationship;

public class ExternalRelationshipSerializationElement : SerializationElementManual
{
	public string Id { get; set; }

	public string RelationshipType { get; set; }

	public string TargetUri { get; set; }

	public static ExternalRelationshipSerializationElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ExternalRelationshipSerializationElement externalRelationshipSerializationElement = new ExternalRelationshipSerializationElement();
		externalRelationshipSerializationElement.ReadFromReader(new BinarySerializationReader(reader));
		return externalRelationshipSerializationElement;
	}

	public static ExternalRelationshipSerializationElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ExternalRelationshipSerializationElement externalRelationshipSerializationElement = new ExternalRelationshipSerializationElement();
		externalRelationshipSerializationElement.ReadFromReader(binarySerializationReader);
		return externalRelationshipSerializationElement;
	}

	public static ExternalRelationshipSerializationElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ExternalRelationshipSerializationElement externalRelationshipSerializationElement = new ExternalRelationshipSerializationElement();
		externalRelationshipSerializationElement.ReadFromReader(binarySerializationReader);
		return externalRelationshipSerializationElement;
	}

	public static ExternalRelationshipSerializationElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ExternalRelationshipSerializationElement externalRelationshipSerializationElement = new ExternalRelationshipSerializationElement();
		externalRelationshipSerializationElement.ReadFromReader(binarySerializationReader);
		return externalRelationshipSerializationElement;
	}

	public static ExternalRelationshipSerializationElement Deserialize(SerializationReader reader)
	{
		ExternalRelationshipSerializationElement externalRelationshipSerializationElement = new ExternalRelationshipSerializationElement();
		externalRelationshipSerializationElement.ReadFromReader(reader);
		return externalRelationshipSerializationElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Id = StringBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			RelationshipType = StringBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				TargetUri = StringBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Id);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, RelationshipType);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TargetUri);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(Id);
				num += StringBinarySerializer.GetBinarySerializedSize(RelationshipType);
				return num + StringBinarySerializer.GetBinarySerializedSize(TargetUri);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
