using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectGroupFragmentElement : SerializationElementManual
{
	public static ObjectGroupFragmentElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectGroupFragmentElement objectGroupFragmentElement = new ObjectGroupFragmentElement();
		objectGroupFragmentElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectGroupFragmentElement;
	}

	public static ObjectGroupFragmentElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentElement objectGroupFragmentElement = new ObjectGroupFragmentElement();
		objectGroupFragmentElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentElement;
	}

	public static ObjectGroupFragmentElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentElement objectGroupFragmentElement = new ObjectGroupFragmentElement();
		objectGroupFragmentElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentElement;
	}

	public static ObjectGroupFragmentElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragmentElement objectGroupFragmentElement = new ObjectGroupFragmentElement();
		objectGroupFragmentElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragmentElement;
	}

	public static ObjectGroupFragmentElement Deserialize(SerializationReader reader)
	{
		ObjectGroupFragmentElement objectGroupFragmentElement = new ObjectGroupFragmentElement();
		objectGroupFragmentElement.ReadFromReader(reader);
		return objectGroupFragmentElement;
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
			return typeof(ObjectGroupFragment2ndElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(ObjectGroupFragment2ndElement))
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
