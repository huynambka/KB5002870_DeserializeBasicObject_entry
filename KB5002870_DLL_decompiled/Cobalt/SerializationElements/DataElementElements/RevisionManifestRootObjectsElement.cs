using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class RevisionManifestRootObjectsElement : SerializationElementManual
{
	public static RevisionManifestRootObjectsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RevisionManifestRootObjectsElement revisionManifestRootObjectsElement = new RevisionManifestRootObjectsElement();
		revisionManifestRootObjectsElement.ReadFromReader(new BinarySerializationReader(reader));
		return revisionManifestRootObjectsElement;
	}

	public static RevisionManifestRootObjectsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestRootObjectsElement revisionManifestRootObjectsElement = new RevisionManifestRootObjectsElement();
		revisionManifestRootObjectsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestRootObjectsElement;
	}

	public static RevisionManifestRootObjectsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestRootObjectsElement revisionManifestRootObjectsElement = new RevisionManifestRootObjectsElement();
		revisionManifestRootObjectsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestRootObjectsElement;
	}

	public static RevisionManifestRootObjectsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RevisionManifestRootObjectsElement revisionManifestRootObjectsElement = new RevisionManifestRootObjectsElement();
		revisionManifestRootObjectsElement.ReadFromReader(binarySerializationReader);
		return revisionManifestRootObjectsElement;
	}

	public static RevisionManifestRootObjectsElement Deserialize(SerializationReader reader)
	{
		RevisionManifestRootObjectsElement revisionManifestRootObjectsElement = new RevisionManifestRootObjectsElement();
		revisionManifestRootObjectsElement.ReadFromReader(reader);
		return revisionManifestRootObjectsElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 3)
		{
			return typeof(RevisionManifestRootObjectElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(RevisionManifestRootObjectElement))
		{
			return 3;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
