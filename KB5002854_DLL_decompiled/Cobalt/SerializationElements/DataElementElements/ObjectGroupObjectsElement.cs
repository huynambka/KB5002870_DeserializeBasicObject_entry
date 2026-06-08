using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectGroupObjectsElement : SerializationElementManual
{
	public static ObjectGroupObjectsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectGroupObjectsElement objectGroupObjectsElement = new ObjectGroupObjectsElement();
		objectGroupObjectsElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectGroupObjectsElement;
	}

	public static ObjectGroupObjectsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupObjectsElement objectGroupObjectsElement = new ObjectGroupObjectsElement();
		objectGroupObjectsElement.ReadFromReader(binarySerializationReader);
		return objectGroupObjectsElement;
	}

	public static ObjectGroupObjectsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupObjectsElement objectGroupObjectsElement = new ObjectGroupObjectsElement();
		objectGroupObjectsElement.ReadFromReader(binarySerializationReader);
		return objectGroupObjectsElement;
	}

	public static ObjectGroupObjectsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupObjectsElement objectGroupObjectsElement = new ObjectGroupObjectsElement();
		objectGroupObjectsElement.ReadFromReader(binarySerializationReader);
		return objectGroupObjectsElement;
	}

	public static ObjectGroupObjectsElement Deserialize(SerializationReader reader)
	{
		ObjectGroupObjectsElement objectGroupObjectsElement = new ObjectGroupObjectsElement();
		objectGroupObjectsElement.ReadFromReader(reader);
		return objectGroupObjectsElement;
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
		case 2:
			return typeof(ObjectGroupObjectElement);
		case 3:
			return typeof(ObjectGroupObjectOdbElement);
		case 4:
			return typeof(ObjectGroupObjectExcludedElement);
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
		if (childElementType == typeof(ObjectGroupObjectElement))
		{
			return 2;
		}
		if (childElementType == typeof(ObjectGroupObjectOdbElement))
		{
			return 3;
		}
		if (childElementType == typeof(ObjectGroupObjectExcludedElement))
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
