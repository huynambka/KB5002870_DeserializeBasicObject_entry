using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements.IndexSerialization;

public class IndexEntryElement : SerializationElementManual
{
	public DataElementId Child { get; set; }

	public ulong RefCount { get; set; }

	public IndexNodeType Type { get; set; }

	public static IndexEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IndexEntryElement indexEntryElement = new IndexEntryElement();
		indexEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return indexEntryElement;
	}

	public static IndexEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexEntryElement indexEntryElement = new IndexEntryElement();
		indexEntryElement.ReadFromReader(binarySerializationReader);
		return indexEntryElement;
	}

	public static IndexEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexEntryElement indexEntryElement = new IndexEntryElement();
		indexEntryElement.ReadFromReader(binarySerializationReader);
		return indexEntryElement;
	}

	public static IndexEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IndexEntryElement indexEntryElement = new IndexEntryElement();
		indexEntryElement.ReadFromReader(binarySerializationReader);
		return indexEntryElement;
	}

	public static IndexEntryElement Deserialize(SerializationReader reader)
	{
		IndexEntryElement indexEntryElement = new IndexEntryElement();
		indexEntryElement.ReadFromReader(reader);
		return indexEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Child = DataElementId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			RefCount = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Type = (IndexNodeType)UInt32BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, Child);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, RefCount);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)Type);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(Child);
				num += UInt64BinarySerializer.GetBinarySerializedSize(RefCount);
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)Type));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
