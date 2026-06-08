using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class IndexEntriesElement : SerializationElementManual
{
	public static IndexEntriesElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexEntriesElement indexEntriesElement = new IndexEntriesElement();
		indexEntriesElement.ReadFromReader(new BinarySerializationReader(reader));
		return indexEntriesElement;
	}

	public static IndexEntriesElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexEntriesElement indexEntriesElement = new IndexEntriesElement();
		indexEntriesElement.ReadFromReader(binarySerializationReader);
		return indexEntriesElement;
	}

	public static IndexEntriesElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexEntriesElement indexEntriesElement = new IndexEntriesElement();
		indexEntriesElement.ReadFromReader(binarySerializationReader);
		return indexEntriesElement;
	}

	public static IndexEntriesElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexEntriesElement indexEntriesElement = new IndexEntriesElement();
		indexEntriesElement.ReadFromReader(binarySerializationReader);
		return indexEntriesElement;
	}

	public static IndexEntriesElement Deserialize(SerializationReader reader)
	{
		IndexEntriesElement indexEntriesElement = new IndexEntriesElement();
		indexEntriesElement.ReadFromReader(reader);
		return indexEntriesElement;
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
		case 2:
			return typeof(RootIndexEntryElement);
		case 3:
			return typeof(CellIdIndexEntryElement);
		case 4:
			return typeof(RevisionIdIndexEntryElement);
		case 5:
			return typeof(GenericIndexEntryElement);
		case 6:
			return typeof(GenericIndexEntryDefaultChildIdElement);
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
		if (childElementType == typeof(RootIndexEntryElement))
		{
			return 2;
		}
		if (childElementType == typeof(CellIdIndexEntryElement))
		{
			return 3;
		}
		if (childElementType == typeof(RevisionIdIndexEntryElement))
		{
			return 4;
		}
		if (childElementType == typeof(GenericIndexEntryElement))
		{
			return 5;
		}
		if (childElementType == typeof(GenericIndexEntryDefaultChildIdElement))
		{
			return 6;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
