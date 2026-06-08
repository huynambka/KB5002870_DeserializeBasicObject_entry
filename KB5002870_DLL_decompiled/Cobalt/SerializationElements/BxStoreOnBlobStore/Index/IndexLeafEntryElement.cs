using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class IndexLeafEntryElement : SerializationElementManual
{
	public byte[] Key { get; set; }

	public Atom Value { get; set; }

	public ulong Bsn { get; set; }

	public static IndexLeafEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexLeafEntryElement indexLeafEntryElement = new IndexLeafEntryElement();
		indexLeafEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return indexLeafEntryElement;
	}

	public static IndexLeafEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntryElement indexLeafEntryElement = new IndexLeafEntryElement();
		indexLeafEntryElement.ReadFromReader(binarySerializationReader);
		return indexLeafEntryElement;
	}

	public static IndexLeafEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntryElement indexLeafEntryElement = new IndexLeafEntryElement();
		indexLeafEntryElement.ReadFromReader(binarySerializationReader);
		return indexLeafEntryElement;
	}

	public static IndexLeafEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexLeafEntryElement indexLeafEntryElement = new IndexLeafEntryElement();
		indexLeafEntryElement.ReadFromReader(binarySerializationReader);
		return indexLeafEntryElement;
	}

	public static IndexLeafEntryElement Deserialize(SerializationReader reader)
	{
		IndexLeafEntryElement indexLeafEntryElement = new IndexLeafEntryElement();
		indexLeafEntryElement.ReadFromReader(reader);
		return indexLeafEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Key = ByteArrayBinarySerializer.ReadFromBinary(reader);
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
		ByteArrayBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Key);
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
				num += ByteArrayBinarySerializer.GetBinarySerializedSize(Key);
				num += Atom.GetBinarySerializedSize(Value);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Bsn);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
