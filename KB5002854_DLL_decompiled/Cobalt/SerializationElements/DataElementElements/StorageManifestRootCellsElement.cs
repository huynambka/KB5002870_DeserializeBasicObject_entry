using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class StorageManifestRootCellsElement : SerializationElementManual
{
	public static StorageManifestRootCellsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StorageManifestRootCellsElement storageManifestRootCellsElement = new StorageManifestRootCellsElement();
		storageManifestRootCellsElement.ReadFromReader(new BinarySerializationReader(reader));
		return storageManifestRootCellsElement;
	}

	public static StorageManifestRootCellsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestRootCellsElement storageManifestRootCellsElement = new StorageManifestRootCellsElement();
		storageManifestRootCellsElement.ReadFromReader(binarySerializationReader);
		return storageManifestRootCellsElement;
	}

	public static StorageManifestRootCellsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestRootCellsElement storageManifestRootCellsElement = new StorageManifestRootCellsElement();
		storageManifestRootCellsElement.ReadFromReader(binarySerializationReader);
		return storageManifestRootCellsElement;
	}

	public static StorageManifestRootCellsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageManifestRootCellsElement storageManifestRootCellsElement = new StorageManifestRootCellsElement();
		storageManifestRootCellsElement.ReadFromReader(binarySerializationReader);
		return storageManifestRootCellsElement;
	}

	public static StorageManifestRootCellsElement Deserialize(SerializationReader reader)
	{
		StorageManifestRootCellsElement storageManifestRootCellsElement = new StorageManifestRootCellsElement();
		storageManifestRootCellsElement.ReadFromReader(reader);
		return storageManifestRootCellsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 3)
		{
			return typeof(StorageManifestRootCellElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(StorageManifestRootCellElement))
		{
			return 3;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
