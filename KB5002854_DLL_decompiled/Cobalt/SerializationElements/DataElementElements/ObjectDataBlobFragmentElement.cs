using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectDataBlobFragmentElement : SerializationElementManual
{
	public static ObjectDataBlobFragmentElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectDataBlobFragmentElement objectDataBlobFragmentElement = new ObjectDataBlobFragmentElement();
		objectDataBlobFragmentElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectDataBlobFragmentElement;
	}

	public static ObjectDataBlobFragmentElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentElement objectDataBlobFragmentElement = new ObjectDataBlobFragmentElement();
		objectDataBlobFragmentElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentElement;
	}

	public static ObjectDataBlobFragmentElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentElement objectDataBlobFragmentElement = new ObjectDataBlobFragmentElement();
		objectDataBlobFragmentElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentElement;
	}

	public static ObjectDataBlobFragmentElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectDataBlobFragmentElement objectDataBlobFragmentElement = new ObjectDataBlobFragmentElement();
		objectDataBlobFragmentElement.ReadFromReader(binarySerializationReader);
		return objectDataBlobFragmentElement;
	}

	public static ObjectDataBlobFragmentElement Deserialize(SerializationReader reader)
	{
		ObjectDataBlobFragmentElement objectDataBlobFragmentElement = new ObjectDataBlobFragmentElement();
		objectDataBlobFragmentElement.ReadFromReader(reader);
		return objectDataBlobFragmentElement;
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
			return typeof(ObjectDataBlobFragmentPartialElement);
		case 2:
			return typeof(ObjectDataBlobFragmentExcludedElement);
		case 3:
			return typeof(DataElementHashElement);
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
		if (childElementType == typeof(ObjectDataBlobFragmentPartialElement))
		{
			return 1;
		}
		if (childElementType == typeof(ObjectDataBlobFragmentExcludedElement))
		{
			return 2;
		}
		if (childElementType == typeof(DataElementHashElement))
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
