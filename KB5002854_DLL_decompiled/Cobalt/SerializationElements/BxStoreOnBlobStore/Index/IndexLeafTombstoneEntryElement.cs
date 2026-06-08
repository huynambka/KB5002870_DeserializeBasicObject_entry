using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class IndexLeafTombstoneEntryElement : SerializationElementManual
{
	public byte[] Key { get; set; }

	public ulong Bsn { get; set; }

	public static IndexLeafTombstoneEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexLeafTombstoneEntryElement indexLeafTombstoneEntryElement = new IndexLeafTombstoneEntryElement();
		indexLeafTombstoneEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return indexLeafTombstoneEntryElement;
	}

	public static IndexLeafTombstoneEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntryElement indexLeafTombstoneEntryElement = new IndexLeafTombstoneEntryElement();
		indexLeafTombstoneEntryElement.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntryElement;
	}

	public static IndexLeafTombstoneEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntryElement indexLeafTombstoneEntryElement = new IndexLeafTombstoneEntryElement();
		indexLeafTombstoneEntryElement.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntryElement;
	}

	public static IndexLeafTombstoneEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntryElement indexLeafTombstoneEntryElement = new IndexLeafTombstoneEntryElement();
		indexLeafTombstoneEntryElement.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntryElement;
	}

	public static IndexLeafTombstoneEntryElement Deserialize(SerializationReader reader)
	{
		IndexLeafTombstoneEntryElement indexLeafTombstoneEntryElement = new IndexLeafTombstoneEntryElement();
		indexLeafTombstoneEntryElement.ReadFromReader(reader);
		return indexLeafTombstoneEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			Key = ByteArrayBinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Bsn = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Key);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Bsn);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(Key);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Bsn);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
