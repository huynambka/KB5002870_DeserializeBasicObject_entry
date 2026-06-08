using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class CurrentRevisionElement : SerializationElementManual
{
	public RevisionId RevisionId { get; set; }

	public static CurrentRevisionElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CurrentRevisionElement currentRevisionElement = new CurrentRevisionElement();
		currentRevisionElement.ReadFromReader(new BinarySerializationReader(reader));
		return currentRevisionElement;
	}

	public static CurrentRevisionElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CurrentRevisionElement currentRevisionElement = new CurrentRevisionElement();
		currentRevisionElement.ReadFromReader(binarySerializationReader);
		return currentRevisionElement;
	}

	public static CurrentRevisionElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CurrentRevisionElement currentRevisionElement = new CurrentRevisionElement();
		currentRevisionElement.ReadFromReader(binarySerializationReader);
		return currentRevisionElement;
	}

	public static CurrentRevisionElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CurrentRevisionElement currentRevisionElement = new CurrentRevisionElement();
		currentRevisionElement.ReadFromReader(binarySerializationReader);
		return currentRevisionElement;
	}

	public static CurrentRevisionElement Deserialize(SerializationReader reader)
	{
		CurrentRevisionElement currentRevisionElement = new CurrentRevisionElement();
		currentRevisionElement.ReadFromReader(reader);
		return currentRevisionElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			RevisionId = RevisionId.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		RevisionId.WriteToBinary(binaryWriter.BinaryWriter, RevisionId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + RevisionId.GetBinarySerializedSize(RevisionId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
