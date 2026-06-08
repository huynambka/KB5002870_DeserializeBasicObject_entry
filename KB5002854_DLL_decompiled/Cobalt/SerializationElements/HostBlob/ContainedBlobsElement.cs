using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostBlob;

public class ContainedBlobsElement : SerializationElementManual
{
	public static ContainedBlobsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ContainedBlobsElement containedBlobsElement = new ContainedBlobsElement();
		containedBlobsElement.ReadFromReader(new BinarySerializationReader(reader));
		return containedBlobsElement;
	}

	public static ContainedBlobsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ContainedBlobsElement containedBlobsElement = new ContainedBlobsElement();
		containedBlobsElement.ReadFromReader(binarySerializationReader);
		return containedBlobsElement;
	}

	public static ContainedBlobsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ContainedBlobsElement containedBlobsElement = new ContainedBlobsElement();
		containedBlobsElement.ReadFromReader(binarySerializationReader);
		return containedBlobsElement;
	}

	public static ContainedBlobsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ContainedBlobsElement containedBlobsElement = new ContainedBlobsElement();
		containedBlobsElement.ReadFromReader(binarySerializationReader);
		return containedBlobsElement;
	}

	public static ContainedBlobsElement Deserialize(SerializationReader reader)
	{
		ContainedBlobsElement containedBlobsElement = new ContainedBlobsElement();
		containedBlobsElement.ReadFromReader(reader);
		return containedBlobsElement;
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
		case 3:
			return typeof(ContainedBlobElement);
		case 5:
			return typeof(ContainedMoveableBlobElement);
		case 6:
			return typeof(ContainedNonAggregatableBlobElement);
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
		if (childElementType == typeof(ContainedBlobElement))
		{
			return 3;
		}
		if (childElementType == typeof(ContainedMoveableBlobElement))
		{
			return 5;
		}
		if (childElementType == typeof(ContainedNonAggregatableBlobElement))
		{
			return 6;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
