using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class RevisionManifestObjectGroupElement : SerializationElementManual
{
	public DataElementId ObjectGroupId { get; set; }

	public static RevisionManifestObjectGroupElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RevisionManifestObjectGroupElement revisionManifestObjectGroupElement = new RevisionManifestObjectGroupElement();
		revisionManifestObjectGroupElement.ReadFromReader(new BinarySerializationReader(reader));
		return revisionManifestObjectGroupElement;
	}

	public static RevisionManifestObjectGroupElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestObjectGroupElement revisionManifestObjectGroupElement = new RevisionManifestObjectGroupElement();
		revisionManifestObjectGroupElement.ReadFromReader(binarySerializationReader);
		return revisionManifestObjectGroupElement;
	}

	public static RevisionManifestObjectGroupElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestObjectGroupElement revisionManifestObjectGroupElement = new RevisionManifestObjectGroupElement();
		revisionManifestObjectGroupElement.ReadFromReader(binarySerializationReader);
		return revisionManifestObjectGroupElement;
	}

	public static RevisionManifestObjectGroupElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestObjectGroupElement revisionManifestObjectGroupElement = new RevisionManifestObjectGroupElement();
		revisionManifestObjectGroupElement.ReadFromReader(binarySerializationReader);
		return revisionManifestObjectGroupElement;
	}

	public static RevisionManifestObjectGroupElement Deserialize(SerializationReader reader)
	{
		RevisionManifestObjectGroupElement revisionManifestObjectGroupElement = new RevisionManifestObjectGroupElement();
		revisionManifestObjectGroupElement.ReadFromReader(reader);
		return revisionManifestObjectGroupElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			ObjectGroupId = DataElementId.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, ObjectGroupId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + DataElementId.GetBinarySerializedSize(ObjectGroupId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
