using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class IndexLeafTombstoneEntry2Element : SerializationElementManual
{
	public ExtendedGuid KeyExtendedGuid1 { get; set; }

	public ulong Bsn { get; set; }

	public static IndexLeafTombstoneEntry2Element Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexLeafTombstoneEntry2Element indexLeafTombstoneEntry2Element = new IndexLeafTombstoneEntry2Element();
		indexLeafTombstoneEntry2Element.ReadFromReader(new BinarySerializationReader(reader));
		return indexLeafTombstoneEntry2Element;
	}

	public static IndexLeafTombstoneEntry2Element Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntry2Element indexLeafTombstoneEntry2Element = new IndexLeafTombstoneEntry2Element();
		indexLeafTombstoneEntry2Element.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntry2Element;
	}

	public static IndexLeafTombstoneEntry2Element Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntry2Element indexLeafTombstoneEntry2Element = new IndexLeafTombstoneEntry2Element();
		indexLeafTombstoneEntry2Element.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntry2Element;
	}

	public static IndexLeafTombstoneEntry2Element Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntry2Element indexLeafTombstoneEntry2Element = new IndexLeafTombstoneEntry2Element();
		indexLeafTombstoneEntry2Element.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntry2Element;
	}

	public static IndexLeafTombstoneEntry2Element Deserialize(SerializationReader reader)
	{
		IndexLeafTombstoneEntry2Element indexLeafTombstoneEntry2Element = new IndexLeafTombstoneEntry2Element();
		indexLeafTombstoneEntry2Element.ReadFromReader(reader);
		return indexLeafTombstoneEntry2Element;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			KeyExtendedGuid1 = ExtendedGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Bsn = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ExtendedGuid.WriteToBinary(binaryWriter.BinaryWriter, KeyExtendedGuid1);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Bsn);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ExtendedGuid.GetBinarySerializedSize(KeyExtendedGuid1);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Bsn);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
