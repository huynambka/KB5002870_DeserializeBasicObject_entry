using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostLockingStoreOnHostBlobStore;

public class MetadataKeyValuePair : SerializationElementManual
{
	public string Key { get; set; }

	public string Value { get; set; }

	public static MetadataKeyValuePair Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		MetadataKeyValuePair metadataKeyValuePair = new MetadataKeyValuePair();
		metadataKeyValuePair.ReadFromReader(new BinarySerializationReader(reader));
		return metadataKeyValuePair;
	}

	public static MetadataKeyValuePair Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MetadataKeyValuePair metadataKeyValuePair = new MetadataKeyValuePair();
		metadataKeyValuePair.ReadFromReader(binarySerializationReader);
		return metadataKeyValuePair;
	}

	public static MetadataKeyValuePair Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MetadataKeyValuePair metadataKeyValuePair = new MetadataKeyValuePair();
		metadataKeyValuePair.ReadFromReader(binarySerializationReader);
		return metadataKeyValuePair;
	}

	public static MetadataKeyValuePair Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		MetadataKeyValuePair metadataKeyValuePair = new MetadataKeyValuePair();
		metadataKeyValuePair.ReadFromReader(binarySerializationReader);
		return metadataKeyValuePair;
	}

	public static MetadataKeyValuePair Deserialize(SerializationReader reader)
	{
		MetadataKeyValuePair metadataKeyValuePair = new MetadataKeyValuePair();
		metadataKeyValuePair.ReadFromReader(reader);
		return metadataKeyValuePair;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Key = StringBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Value = StringBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Key);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Value);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(Key);
				return num + StringBinarySerializer.GetBinarySerializedSize(Value);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
