using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class RevisionIdIndexEntryElement : SerializationElementManual
{
	public RevisionId RevisionId { get; set; }

	public DataElementId DataElementId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public static RevisionIdIndexEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RevisionIdIndexEntryElement revisionIdIndexEntryElement = new RevisionIdIndexEntryElement();
		revisionIdIndexEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return revisionIdIndexEntryElement;
	}

	public static RevisionIdIndexEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionIdIndexEntryElement revisionIdIndexEntryElement = new RevisionIdIndexEntryElement();
		revisionIdIndexEntryElement.ReadFromReader(binarySerializationReader);
		return revisionIdIndexEntryElement;
	}

	public static RevisionIdIndexEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionIdIndexEntryElement revisionIdIndexEntryElement = new RevisionIdIndexEntryElement();
		revisionIdIndexEntryElement.ReadFromReader(binarySerializationReader);
		return revisionIdIndexEntryElement;
	}

	public static RevisionIdIndexEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionIdIndexEntryElement revisionIdIndexEntryElement = new RevisionIdIndexEntryElement();
		revisionIdIndexEntryElement.ReadFromReader(binarySerializationReader);
		return revisionIdIndexEntryElement;
	}

	public static RevisionIdIndexEntryElement Deserialize(SerializationReader reader)
	{
		RevisionIdIndexEntryElement revisionIdIndexEntryElement = new RevisionIdIndexEntryElement();
		revisionIdIndexEntryElement.ReadFromReader(reader);
		return revisionIdIndexEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		RevisionId = RevisionId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			DataElementId = DataElementId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				SerialNumber = SerialNumber.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		RevisionId.WriteToBinary(binaryWriter.BinaryWriter, RevisionId);
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, DataElementId);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumber);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += RevisionId.GetBinarySerializedSize(RevisionId);
				num += DataElementId.GetBinarySerializedSize(DataElementId);
				return num + SerialNumber.GetBinarySerializedSize(SerialNumber);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
