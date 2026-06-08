using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class RevisionManifestIdsElement : SerializationElementManual
{
	public RevisionId RevisionId { get; set; }

	public RevisionId BaseRevisionId { get; set; }

	public static RevisionManifestIdsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RevisionManifestIdsElement revisionManifestIdsElement = new RevisionManifestIdsElement();
		revisionManifestIdsElement.ReadFromReader(new BinarySerializationReader(reader));
		return revisionManifestIdsElement;
	}

	public static RevisionManifestIdsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestIdsElement revisionManifestIdsElement = new RevisionManifestIdsElement();
		revisionManifestIdsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestIdsElement;
	}

	public static RevisionManifestIdsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestIdsElement revisionManifestIdsElement = new RevisionManifestIdsElement();
		revisionManifestIdsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestIdsElement;
	}

	public static RevisionManifestIdsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestIdsElement revisionManifestIdsElement = new RevisionManifestIdsElement();
		revisionManifestIdsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestIdsElement;
	}

	public static RevisionManifestIdsElement Deserialize(SerializationReader reader)
	{
		RevisionManifestIdsElement revisionManifestIdsElement = new RevisionManifestIdsElement();
		revisionManifestIdsElement.ReadFromReader(reader);
		return revisionManifestIdsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			RevisionId = RevisionId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				BaseRevisionId = RevisionId.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		RevisionId.WriteToBinary(binaryWriter.BinaryWriter, RevisionId);
		RevisionId.WriteToBinary(binaryWriter.BinaryWriter, BaseRevisionId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += RevisionId.GetBinarySerializedSize(RevisionId);
				return num + RevisionId.GetBinarySerializedSize(BaseRevisionId);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
