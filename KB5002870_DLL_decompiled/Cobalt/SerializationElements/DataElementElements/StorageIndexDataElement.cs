using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class StorageIndexDataElement : SerializationElementManual
{
	public static StorageIndexDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		StorageIndexDataElement storageIndexDataElement = new StorageIndexDataElement();
		storageIndexDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return storageIndexDataElement;
	}

	public static StorageIndexDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageIndexDataElement storageIndexDataElement = new StorageIndexDataElement();
		storageIndexDataElement.ReadFromReader(binarySerializationReader);
		return storageIndexDataElement;
	}

	public static StorageIndexDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageIndexDataElement storageIndexDataElement = new StorageIndexDataElement();
		storageIndexDataElement.ReadFromReader(binarySerializationReader);
		return storageIndexDataElement;
	}

	public static StorageIndexDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		StorageIndexDataElement storageIndexDataElement = new StorageIndexDataElement();
		storageIndexDataElement.ReadFromReader(binarySerializationReader);
		return storageIndexDataElement;
	}

	public static StorageIndexDataElement Deserialize(SerializationReader reader)
	{
		StorageIndexDataElement storageIndexDataElement = new StorageIndexDataElement();
		storageIndexDataElement.ReadFromReader(reader);
		return storageIndexDataElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(IndexEntriesElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(IndexEntriesElement))
		{
			return 1;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
