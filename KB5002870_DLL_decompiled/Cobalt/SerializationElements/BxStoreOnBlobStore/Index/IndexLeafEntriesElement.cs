using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class IndexLeafEntriesElement : SerializationElementManual
{
	public int EntryCount { get; set; }

	public static IndexLeafEntriesElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexLeafEntriesElement indexLeafEntriesElement = new IndexLeafEntriesElement();
		indexLeafEntriesElement.ReadFromReader(new BinarySerializationReader(reader));
		return indexLeafEntriesElement;
	}

	public static IndexLeafEntriesElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntriesElement indexLeafEntriesElement = new IndexLeafEntriesElement();
		indexLeafEntriesElement.ReadFromReader(binarySerializationReader);
		return indexLeafEntriesElement;
	}

	public static IndexLeafEntriesElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntriesElement indexLeafEntriesElement = new IndexLeafEntriesElement();
		indexLeafEntriesElement.ReadFromReader(binarySerializationReader);
		return indexLeafEntriesElement;
	}

	public static IndexLeafEntriesElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntriesElement indexLeafEntriesElement = new IndexLeafEntriesElement();
		indexLeafEntriesElement.ReadFromReader(binarySerializationReader);
		return indexLeafEntriesElement;
	}

	public static IndexLeafEntriesElement Deserialize(SerializationReader reader)
	{
		IndexLeafEntriesElement indexLeafEntriesElement = new IndexLeafEntriesElement();
		indexLeafEntriesElement.ReadFromReader(reader);
		return indexLeafEntriesElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			EntryCount = Primitives.ReadInt32(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		Primitives.WriteInt32(binaryWriter.BinaryWriter, EntryCount);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + Primitives.SerializedSizeOfInt32(EntryCount));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 3:
			return typeof(IndexLeafEntryElement);
		case 4:
			return typeof(IndexLeafEntry2Element);
		case 5:
			return typeof(IndexLeafEntry3Element);
		case 6:
			return typeof(IndexLeafTombstoneEntryElement);
		case 7:
			return typeof(IndexLeafTombstoneEntry2Element);
		case 8:
			return typeof(IndexLeafTombstoneEntry3Element);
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
		if (childElementType == typeof(IndexLeafEntryElement))
		{
			return 3;
		}
		if (childElementType == typeof(IndexLeafEntry2Element))
		{
			return 4;
		}
		if (childElementType == typeof(IndexLeafEntry3Element))
		{
			return 5;
		}
		if (childElementType == typeof(IndexLeafTombstoneEntryElement))
		{
			return 6;
		}
		if (childElementType == typeof(IndexLeafTombstoneEntry2Element))
		{
			return 7;
		}
		if (childElementType == typeof(IndexLeafTombstoneEntry3Element))
		{
			return 8;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
