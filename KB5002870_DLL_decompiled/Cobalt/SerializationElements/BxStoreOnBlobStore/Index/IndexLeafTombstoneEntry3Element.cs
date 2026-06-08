using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class IndexLeafTombstoneEntry3Element : SerializationElementManual
{
	public ExtendedGuid KeyExtendedGuid1 { get; set; }

	public ExtendedGuid KeyExtendedGuid2 { get; set; }

	public ulong Bsn { get; set; }

	public static IndexLeafTombstoneEntry3Element Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexLeafTombstoneEntry3Element indexLeafTombstoneEntry3Element = new IndexLeafTombstoneEntry3Element();
		indexLeafTombstoneEntry3Element.ReadFromReader(new BinarySerializationReader(reader));
		return indexLeafTombstoneEntry3Element;
	}

	public static IndexLeafTombstoneEntry3Element Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntry3Element indexLeafTombstoneEntry3Element = new IndexLeafTombstoneEntry3Element();
		indexLeafTombstoneEntry3Element.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntry3Element;
	}

	public static IndexLeafTombstoneEntry3Element Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntry3Element indexLeafTombstoneEntry3Element = new IndexLeafTombstoneEntry3Element();
		indexLeafTombstoneEntry3Element.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntry3Element;
	}

	public static IndexLeafTombstoneEntry3Element Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafTombstoneEntry3Element indexLeafTombstoneEntry3Element = new IndexLeafTombstoneEntry3Element();
		indexLeafTombstoneEntry3Element.ReadFromReader(binarySerializationReader);
		return indexLeafTombstoneEntry3Element;
	}

	public static IndexLeafTombstoneEntry3Element Deserialize(SerializationReader reader)
	{
		IndexLeafTombstoneEntry3Element indexLeafTombstoneEntry3Element = new IndexLeafTombstoneEntry3Element();
		indexLeafTombstoneEntry3Element.ReadFromReader(reader);
		return indexLeafTombstoneEntry3Element;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		KeyExtendedGuid1 = ExtendedGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			KeyExtendedGuid2 = ExtendedGuid.ReadFromBinary(reader);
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
		ExtendedGuid.WriteToBinary(binaryWriter.BinaryWriter, KeyExtendedGuid2);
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
				num += ExtendedGuid.GetBinarySerializedSize(KeyExtendedGuid2);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Bsn);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
