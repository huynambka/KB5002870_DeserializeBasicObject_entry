using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class RevisionManifestRootObjectElement : SerializationElementManual
{
	public RootId RootId { get; set; }

	public ObjectId ObjectId { get; set; }

	public static RevisionManifestRootObjectElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RevisionManifestRootObjectElement revisionManifestRootObjectElement = new RevisionManifestRootObjectElement();
		revisionManifestRootObjectElement.ReadFromReader(new BinarySerializationReader(reader));
		return revisionManifestRootObjectElement;
	}

	public static RevisionManifestRootObjectElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestRootObjectElement revisionManifestRootObjectElement = new RevisionManifestRootObjectElement();
		revisionManifestRootObjectElement.ReadFromReader(binarySerializationReader);
		return revisionManifestRootObjectElement;
	}

	public static RevisionManifestRootObjectElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestRootObjectElement revisionManifestRootObjectElement = new RevisionManifestRootObjectElement();
		revisionManifestRootObjectElement.ReadFromReader(binarySerializationReader);
		return revisionManifestRootObjectElement;
	}

	public static RevisionManifestRootObjectElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestRootObjectElement revisionManifestRootObjectElement = new RevisionManifestRootObjectElement();
		revisionManifestRootObjectElement.ReadFromReader(binarySerializationReader);
		return revisionManifestRootObjectElement;
	}

	public static RevisionManifestRootObjectElement Deserialize(SerializationReader reader)
	{
		RevisionManifestRootObjectElement revisionManifestRootObjectElement = new RevisionManifestRootObjectElement();
		revisionManifestRootObjectElement.ReadFromReader(reader);
		return revisionManifestRootObjectElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			RootId = RootId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ObjectId = ObjectId.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		RootId.WriteToBinary(binaryWriter.BinaryWriter, RootId);
		ObjectId.WriteToBinary(binaryWriter.BinaryWriter, ObjectId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += RootId.GetBinarySerializedSize(RootId);
				return num + ObjectId.GetBinarySerializedSize(ObjectId);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
