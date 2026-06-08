using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements.IndexSerialization;

public class RmIndexSupplementalEntryElement : SerializationElementManual
{
	public ulong RevisionManifestChainRefCount { get; set; }

	public static RmIndexSupplementalEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RmIndexSupplementalEntryElement rmIndexSupplementalEntryElement = new RmIndexSupplementalEntryElement();
		rmIndexSupplementalEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return rmIndexSupplementalEntryElement;
	}

	public static RmIndexSupplementalEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RmIndexSupplementalEntryElement rmIndexSupplementalEntryElement = new RmIndexSupplementalEntryElement();
		rmIndexSupplementalEntryElement.ReadFromReader(binarySerializationReader);
		return rmIndexSupplementalEntryElement;
	}

	public static RmIndexSupplementalEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RmIndexSupplementalEntryElement rmIndexSupplementalEntryElement = new RmIndexSupplementalEntryElement();
		rmIndexSupplementalEntryElement.ReadFromReader(binarySerializationReader);
		return rmIndexSupplementalEntryElement;
	}

	public static RmIndexSupplementalEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RmIndexSupplementalEntryElement rmIndexSupplementalEntryElement = new RmIndexSupplementalEntryElement();
		rmIndexSupplementalEntryElement.ReadFromReader(binarySerializationReader);
		return rmIndexSupplementalEntryElement;
	}

	public static RmIndexSupplementalEntryElement Deserialize(SerializationReader reader)
	{
		RmIndexSupplementalEntryElement rmIndexSupplementalEntryElement = new RmIndexSupplementalEntryElement();
		rmIndexSupplementalEntryElement.ReadFromReader(reader);
		return rmIndexSupplementalEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			RevisionManifestChainRefCount = UInt64BinarySerializer.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, RevisionManifestChainRefCount);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + UInt64BinarySerializer.GetBinarySerializedSize(RevisionManifestChainRefCount));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
