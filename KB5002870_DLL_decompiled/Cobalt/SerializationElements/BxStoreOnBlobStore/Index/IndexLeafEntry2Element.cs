using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class IndexLeafEntry2Element : SerializationElementManual
{
	public ExtendedGuid KeyExtendedGuid1 { get; set; }

	public Atom Value { get; set; }

	public ulong Bsn { get; set; }

	public static IndexLeafEntry2Element Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexLeafEntry2Element indexLeafEntry2Element = new IndexLeafEntry2Element();
		indexLeafEntry2Element.ReadFromReader(new BinarySerializationReader(reader));
		return indexLeafEntry2Element;
	}

	public static IndexLeafEntry2Element Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntry2Element indexLeafEntry2Element = new IndexLeafEntry2Element();
		indexLeafEntry2Element.ReadFromReader(binarySerializationReader);
		return indexLeafEntry2Element;
	}

	public static IndexLeafEntry2Element Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntry2Element indexLeafEntry2Element = new IndexLeafEntry2Element();
		indexLeafEntry2Element.ReadFromReader(binarySerializationReader);
		return indexLeafEntry2Element;
	}

	public static IndexLeafEntry2Element Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntry2Element indexLeafEntry2Element = new IndexLeafEntry2Element();
		indexLeafEntry2Element.ReadFromReader(binarySerializationReader);
		return indexLeafEntry2Element;
	}

	public static IndexLeafEntry2Element Deserialize(SerializationReader reader)
	{
		IndexLeafEntry2Element indexLeafEntry2Element = new IndexLeafEntry2Element();
		indexLeafEntry2Element.ReadFromReader(reader);
		return indexLeafEntry2Element;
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
			Value = Atom.ReadFromBinary(reader);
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
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Value);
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
				num += Atom.GetBinarySerializedSize(Value);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Bsn);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
