using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementGraphOnStoreElements;

public class CoherentRevisionEntryElement : SerializationElementManual
{
	public CellId CellId { get; set; }

	public RevisionId RevisionId { get; set; }

	public static CoherentRevisionEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CoherentRevisionEntryElement coherentRevisionEntryElement = new CoherentRevisionEntryElement();
		coherentRevisionEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return coherentRevisionEntryElement;
	}

	public static CoherentRevisionEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CoherentRevisionEntryElement coherentRevisionEntryElement = new CoherentRevisionEntryElement();
		coherentRevisionEntryElement.ReadFromReader(binarySerializationReader);
		return coherentRevisionEntryElement;
	}

	public static CoherentRevisionEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CoherentRevisionEntryElement coherentRevisionEntryElement = new CoherentRevisionEntryElement();
		coherentRevisionEntryElement.ReadFromReader(binarySerializationReader);
		return coherentRevisionEntryElement;
	}

	public static CoherentRevisionEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CoherentRevisionEntryElement coherentRevisionEntryElement = new CoherentRevisionEntryElement();
		coherentRevisionEntryElement.ReadFromReader(binarySerializationReader);
		return coherentRevisionEntryElement;
	}

	public static CoherentRevisionEntryElement Deserialize(SerializationReader reader)
	{
		CoherentRevisionEntryElement coherentRevisionEntryElement = new CoherentRevisionEntryElement();
		coherentRevisionEntryElement.ReadFromReader(reader);
		return coherentRevisionEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			CellId = CellId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				RevisionId = RevisionId.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		CellId.WriteToBinary(binaryWriter.BinaryWriter, CellId);
		RevisionId.WriteToBinary(binaryWriter.BinaryWriter, RevisionId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += CellId.GetBinarySerializedSize(CellId);
				return num + RevisionId.GetBinarySerializedSize(RevisionId);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
