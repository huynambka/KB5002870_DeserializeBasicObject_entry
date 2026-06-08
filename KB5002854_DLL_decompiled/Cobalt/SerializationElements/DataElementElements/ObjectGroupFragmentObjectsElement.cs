using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectGroupFragmentObjectsElement : SerializationElementManual
{
	public static ObjectGroupFragmentObjectsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectGroupFragmentObjectsElement objectGroupFragmentObjectsElement = new ObjectGroupFragmentObjectsElement();
		objectGroupFragmentObjectsElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectGroupFragmentObjectsElement;
	}

	public static ObjectGroupFragmentObjectsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentObjectsElement objectGroupFragmentObjectsElement = new ObjectGroupFragmentObjectsElement();
		objectGroupFragmentObjectsElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentObjectsElement;
	}

	public static ObjectGroupFragmentObjectsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentObjectsElement objectGroupFragmentObjectsElement = new ObjectGroupFragmentObjectsElement();
		objectGroupFragmentObjectsElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentObjectsElement;
	}

	public static ObjectGroupFragmentObjectsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentObjectsElement objectGroupFragmentObjectsElement = new ObjectGroupFragmentObjectsElement();
		objectGroupFragmentObjectsElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentObjectsElement;
	}

	public static ObjectGroupFragmentObjectsElement Deserialize(SerializationReader reader)
	{
		ObjectGroupFragmentObjectsElement objectGroupFragmentObjectsElement = new ObjectGroupFragmentObjectsElement();
		objectGroupFragmentObjectsElement.ReadFromReader(reader);
		return objectGroupFragmentObjectsElement;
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
			return typeof(ObjectGroupFragmentObjectElement);
		case 4:
			return typeof(ObjectGroupFragmentObjectOdbElement);
		case 5:
			return typeof(ObjectGroupFragmentObjectDescElement);
		case 6:
			return typeof(ObjectGroupFragmentObjectFragmentElement);
		case 7:
			return typeof(ObjectGroupFragmentObjectExclDescElement);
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
		if (childElementType == typeof(ObjectGroupFragmentObjectElement))
		{
			return 3;
		}
		if (childElementType == typeof(ObjectGroupFragmentObjectOdbElement))
		{
			return 4;
		}
		if (childElementType == typeof(ObjectGroupFragmentObjectDescElement))
		{
			return 5;
		}
		if (childElementType == typeof(ObjectGroupFragmentObjectFragmentElement))
		{
			return 6;
		}
		if (childElementType == typeof(ObjectGroupFragmentObjectExclDescElement))
		{
			return 7;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
