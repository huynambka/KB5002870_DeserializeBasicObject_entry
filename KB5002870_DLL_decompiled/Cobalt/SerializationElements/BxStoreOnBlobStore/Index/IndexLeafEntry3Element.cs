using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class IndexLeafEntry3Element : SerializationElementManual
{
	public ExtendedGuid KeyExtendedGuid1 { get; set; }

	public ExtendedGuid KeyExtendedGuid2 { get; set; }

	public Atom Value { get; set; }

	public ulong Bsn { get; set; }

	public static IndexLeafEntry3Element Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexLeafEntry3Element indexLeafEntry3Element = new IndexLeafEntry3Element();
		indexLeafEntry3Element.ReadFromReader(new BinarySerializationReader(reader));
		return indexLeafEntry3Element;
	}

	public static IndexLeafEntry3Element Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntry3Element indexLeafEntry3Element = new IndexLeafEntry3Element();
		indexLeafEntry3Element.ReadFromReader(binarySerializationReader);
		return indexLeafEntry3Element;
	}

	public static IndexLeafEntry3Element Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntry3Element indexLeafEntry3Element = new IndexLeafEntry3Element();
		indexLeafEntry3Element.ReadFromReader(binarySerializationReader);
		return indexLeafEntry3Element;
	}

	public static IndexLeafEntry3Element Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntry3Element indexLeafEntry3Element = new IndexLeafEntry3Element();
		indexLeafEntry3Element.ReadFromReader(binarySerializationReader);
		return indexLeafEntry3Element;
	}

	public static IndexLeafEntry3Element Deserialize(SerializationReader reader)
	{
		IndexLeafEntry3Element indexLeafEntry3Element = new IndexLeafEntry3Element();
		indexLeafEntry3Element.ReadFromReader(reader);
		return indexLeafEntry3Element;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		KeyExtendedGuid1 = ExtendedGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		KeyExtendedGuid2 = ExtendedGuid.ReadFromBinary(reader);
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
		ExtendedGuid.WriteToBinary(binaryWriter.BinaryWriter, KeyExtendedGuid2);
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
				num += ExtendedGuid.GetBinarySerializedSize(KeyExtendedGuid2);
				num += Atom.GetBinarySerializedSize(Value);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Bsn);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
