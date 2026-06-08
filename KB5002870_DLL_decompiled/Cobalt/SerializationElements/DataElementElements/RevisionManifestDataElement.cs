using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class RevisionManifestDataElement : SerializationElementManual
{
	public static RevisionManifestDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RevisionManifestDataElement revisionManifestDataElement = new RevisionManifestDataElement();
		revisionManifestDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return revisionManifestDataElement;
	}

	public static RevisionManifestDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestDataElement revisionManifestDataElement = new RevisionManifestDataElement();
		revisionManifestDataElement.ReadFromReader(binarySerializationReader);
		return revisionManifestDataElement;
	}

	public static RevisionManifestDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestDataElement revisionManifestDataElement = new RevisionManifestDataElement();
		revisionManifestDataElement.ReadFromReader(binarySerializationReader);
		return revisionManifestDataElement;
	}

	public static RevisionManifestDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestDataElement revisionManifestDataElement = new RevisionManifestDataElement();
		revisionManifestDataElement.ReadFromReader(binarySerializationReader);
		return revisionManifestDataElement;
	}

	public static RevisionManifestDataElement Deserialize(SerializationReader reader)
	{
		RevisionManifestDataElement revisionManifestDataElement = new RevisionManifestDataElement();
		revisionManifestDataElement.ReadFromReader(reader);
		return revisionManifestDataElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(RevisionManifestIdsElement);
		case 2:
			return typeof(RevisionManifestRootObjectsElement);
		case 4:
			return typeof(RevisionManifestObjectGroupsElement);
		default:
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return null;
		}
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(RevisionManifestIdsElement))
		{
			return 1;
		}
		if (childElementType == typeof(RevisionManifestRootObjectsElement))
		{
			return 2;
		}
		if (childElementType == typeof(RevisionManifestObjectGroupsElement))
		{
			return 4;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
