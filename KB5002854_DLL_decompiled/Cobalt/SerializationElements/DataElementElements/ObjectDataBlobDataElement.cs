using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectDataBlobDataElement : SerializationElementManual
{
	public static ObjectDataBlobDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectDataBlobDataElement objectDataBlobDataElement = new ObjectDataBlobDataElement();
		objectDataBlobDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectDataBlobDataElement;
	}

	public static ObjectDataBlobDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobDataElement objectDataBlobDataElement = new ObjectDataBlobDataElement();
		objectDataBlobDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobDataElement;
	}

	public static ObjectDataBlobDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobDataElement objectDataBlobDataElement = new ObjectDataBlobDataElement();
		objectDataBlobDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobDataElement;
	}

	public static ObjectDataBlobDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobDataElement objectDataBlobDataElement = new ObjectDataBlobDataElement();
		objectDataBlobDataElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobDataElement;
	}

	public static ObjectDataBlobDataElement Deserialize(SerializationReader reader)
	{
		ObjectDataBlobDataElement objectDataBlobDataElement = new ObjectDataBlobDataElement();
		objectDataBlobDataElement.ReadFromReader(reader);
		return objectDataBlobDataElement;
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
			return typeof(ObjectDataBlobFullDataElement);
		case 2:
			return typeof(ObjectDataBlobExcludedDataElement);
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
		if (childElementType == typeof(ObjectDataBlobFullDataElement))
		{
			return 1;
		}
		if (childElementType == typeof(ObjectDataBlobExcludedDataElement))
		{
			return 2;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
