using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements;

public class OrphanedEntryElement : SerializationElementManual
{
	public DataElementId OrphanedDataElementId { get; set; }

	public static OrphanedEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		OrphanedEntryElement orphanedEntryElement = new OrphanedEntryElement();
		orphanedEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return orphanedEntryElement;
	}

	public static OrphanedEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OrphanedEntryElement orphanedEntryElement = new OrphanedEntryElement();
		orphanedEntryElement.ReadFromReader(binarySerializationReader);
		return orphanedEntryElement;
	}

	public static OrphanedEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OrphanedEntryElement orphanedEntryElement = new OrphanedEntryElement();
		orphanedEntryElement.ReadFromReader(binarySerializationReader);
		return orphanedEntryElement;
	}

	public static OrphanedEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		OrphanedEntryElement orphanedEntryElement = new OrphanedEntryElement();
		orphanedEntryElement.ReadFromReader(binarySerializationReader);
		return orphanedEntryElement;
	}

	public static OrphanedEntryElement Deserialize(SerializationReader reader)
	{
		OrphanedEntryElement orphanedEntryElement = new OrphanedEntryElement();
		orphanedEntryElement.ReadFromReader(reader);
		return orphanedEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			OrphanedDataElementId = DataElementId.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, OrphanedDataElementId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + DataElementId.GetBinarySerializedSize(OrphanedDataElementId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
