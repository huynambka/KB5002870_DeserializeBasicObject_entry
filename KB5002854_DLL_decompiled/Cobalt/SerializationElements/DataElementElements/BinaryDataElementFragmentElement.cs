using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class BinaryDataElementFragmentElement : SerializationElementManual
{
	public static BinaryDataElementFragmentElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		BinaryDataElementFragmentElement binaryDataElementFragmentElement = new BinaryDataElementFragmentElement();
		binaryDataElementFragmentElement.ReadFromReader(new BinarySerializationReader(reader));
		return binaryDataElementFragmentElement;
	}

	public static BinaryDataElementFragmentElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BinaryDataElementFragmentElement binaryDataElementFragmentElement = new BinaryDataElementFragmentElement();
		binaryDataElementFragmentElement.ReadFromReader(binarySerializationReader);
		return binaryDataElementFragmentElement;
	}

	public static BinaryDataElementFragmentElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BinaryDataElementFragmentElement binaryDataElementFragmentElement = new BinaryDataElementFragmentElement();
		binaryDataElementFragmentElement.ReadFromReader(binarySerializationReader);
		return binaryDataElementFragmentElement;
	}

	public static BinaryDataElementFragmentElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BinaryDataElementFragmentElement binaryDataElementFragmentElement = new BinaryDataElementFragmentElement();
		binaryDataElementFragmentElement.ReadFromReader(binarySerializationReader);
		return binaryDataElementFragmentElement;
	}

	public static BinaryDataElementFragmentElement Deserialize(SerializationReader reader)
	{
		BinaryDataElementFragmentElement binaryDataElementFragmentElement = new BinaryDataElementFragmentElement();
		binaryDataElementFragmentElement.ReadFromReader(reader);
		return binaryDataElementFragmentElement;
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
			return typeof(DataElementFragmentElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(DataElementFragmentElement))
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
