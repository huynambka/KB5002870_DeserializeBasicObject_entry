using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class StorageManifestDataElement : SerializationElementManual
{
	public static StorageManifestDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StorageManifestDataElement storageManifestDataElement = new StorageManifestDataElement();
		storageManifestDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return storageManifestDataElement;
	}

	public static StorageManifestDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestDataElement storageManifestDataElement = new StorageManifestDataElement();
		storageManifestDataElement.ReadFromReader(binarySerializationReader);
		return storageManifestDataElement;
	}

	public static StorageManifestDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestDataElement storageManifestDataElement = new StorageManifestDataElement();
		storageManifestDataElement.ReadFromReader(binarySerializationReader);
		return storageManifestDataElement;
	}

	public static StorageManifestDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestDataElement storageManifestDataElement = new StorageManifestDataElement();
		storageManifestDataElement.ReadFromReader(binarySerializationReader);
		return storageManifestDataElement;
	}

	public static StorageManifestDataElement Deserialize(SerializationReader reader)
	{
		StorageManifestDataElement storageManifestDataElement = new StorageManifestDataElement();
		storageManifestDataElement.ReadFromReader(reader);
		return storageManifestDataElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(StorageManifestSchemaElement);
		case 2:
			return typeof(StorageManifestRootCellsElement);
		default:
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return null;
		}
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(StorageManifestSchemaElement))
		{
			return 1;
		}
		if (childElementType == typeof(StorageManifestRootCellsElement))
		{
			return 2;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
