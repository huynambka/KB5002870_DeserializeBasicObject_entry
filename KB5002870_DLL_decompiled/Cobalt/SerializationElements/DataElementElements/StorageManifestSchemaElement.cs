using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class StorageManifestSchemaElement : SerializationElementManual
{
	public ArrayGuid SchemaId { get; set; }

	public static StorageManifestSchemaElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StorageManifestSchemaElement storageManifestSchemaElement = new StorageManifestSchemaElement();
		storageManifestSchemaElement.ReadFromReader(new BinarySerializationReader(reader));
		return storageManifestSchemaElement;
	}

	public static StorageManifestSchemaElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestSchemaElement storageManifestSchemaElement = new StorageManifestSchemaElement();
		storageManifestSchemaElement.ReadFromReader(binarySerializationReader);
		return storageManifestSchemaElement;
	}

	public static StorageManifestSchemaElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestSchemaElement storageManifestSchemaElement = new StorageManifestSchemaElement();
		storageManifestSchemaElement.ReadFromReader(binarySerializationReader);
		return storageManifestSchemaElement;
	}

	public static StorageManifestSchemaElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestSchemaElement storageManifestSchemaElement = new StorageManifestSchemaElement();
		storageManifestSchemaElement.ReadFromReader(binarySerializationReader);
		return storageManifestSchemaElement;
	}

	public static StorageManifestSchemaElement Deserialize(SerializationReader reader)
	{
		StorageManifestSchemaElement storageManifestSchemaElement = new StorageManifestSchemaElement();
		storageManifestSchemaElement.ReadFromReader(reader);
		return storageManifestSchemaElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			SchemaId = ArrayGuid.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, SchemaId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + ArrayGuid.GetBinarySerializedSize(SchemaId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
