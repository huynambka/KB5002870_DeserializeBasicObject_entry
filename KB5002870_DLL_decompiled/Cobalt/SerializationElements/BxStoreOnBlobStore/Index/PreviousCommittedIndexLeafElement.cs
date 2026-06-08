using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.BxStoreOnBlobStore.Index;

public class PreviousCommittedIndexLeafElement : SerializationElementManual
{
	public int EntryCount { get; set; }

	public static PreviousCommittedIndexLeafElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		PreviousCommittedIndexLeafElement previousCommittedIndexLeafElement = new PreviousCommittedIndexLeafElement();
		previousCommittedIndexLeafElement.ReadFromReader(new BinarySerializationReader(reader));
		return previousCommittedIndexLeafElement;
	}

	public static PreviousCommittedIndexLeafElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PreviousCommittedIndexLeafElement previousCommittedIndexLeafElement = new PreviousCommittedIndexLeafElement();
		previousCommittedIndexLeafElement.ReadFromReader(binarySerializationReader);
		return previousCommittedIndexLeafElement;
	}

	public static PreviousCommittedIndexLeafElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PreviousCommittedIndexLeafElement previousCommittedIndexLeafElement = new PreviousCommittedIndexLeafElement();
		previousCommittedIndexLeafElement.ReadFromReader(binarySerializationReader);
		return previousCommittedIndexLeafElement;
	}

	public static PreviousCommittedIndexLeafElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		PreviousCommittedIndexLeafElement previousCommittedIndexLeafElement = new PreviousCommittedIndexLeafElement();
		previousCommittedIndexLeafElement.ReadFromReader(binarySerializationReader);
		return previousCommittedIndexLeafElement;
	}

	public static PreviousCommittedIndexLeafElement Deserialize(SerializationReader reader)
	{
		PreviousCommittedIndexLeafElement previousCommittedIndexLeafElement = new PreviousCommittedIndexLeafElement();
		previousCommittedIndexLeafElement.ReadFromReader(reader);
		return previousCommittedIndexLeafElement;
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
}
