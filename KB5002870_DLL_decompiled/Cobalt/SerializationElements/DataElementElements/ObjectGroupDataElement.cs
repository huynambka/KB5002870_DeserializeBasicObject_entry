using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectGroupDataElement : SerializationElementManual
{
	public static ObjectGroupDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectGroupDataElement objectGroupDataElement = new ObjectGroupDataElement();
		objectGroupDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectGroupDataElement;
	}

	public static ObjectGroupDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupDataElement objectGroupDataElement = new ObjectGroupDataElement();
		objectGroupDataElement.ReadFromReader(binarySerializationReader);
		return objectGroupDataElement;
	}

	public static ObjectGroupDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupDataElement objectGroupDataElement = new ObjectGroupDataElement();
		objectGroupDataElement.ReadFromReader(binarySerializationReader);
		return objectGroupDataElement;
	}

	public static ObjectGroupDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupDataElement objectGroupDataElement = new ObjectGroupDataElement();
		objectGroupDataElement.ReadFromReader(binarySerializationReader);
		return objectGroupDataElement;
	}

	public static ObjectGroupDataElement Deserialize(SerializationReader reader)
	{
		ObjectGroupDataElement objectGroupDataElement = new ObjectGroupDataElement();
		objectGroupDataElement.ReadFromReader(reader);
		return objectGroupDataElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(ObjectGroupObjectsElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(ObjectGroupObjectsElement))
		{
			return 1;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
