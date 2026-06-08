using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementCollection;

public class DataElementCollectionElement : SerializationElementManual
{
	public static DataElementCollectionElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementCollectionElement dataElementCollectionElement = new DataElementCollectionElement();
		dataElementCollectionElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementCollectionElement;
	}

	public static DataElementCollectionElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementCollectionElement dataElementCollectionElement = new DataElementCollectionElement();
		dataElementCollectionElement.ReadFromReader(binarySerializationReader);
		return dataElementCollectionElement;
	}

	public static DataElementCollectionElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementCollectionElement dataElementCollectionElement = new DataElementCollectionElement();
		dataElementCollectionElement.ReadFromReader(binarySerializationReader);
		return dataElementCollectionElement;
	}

	public static DataElementCollectionElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementCollectionElement dataElementCollectionElement = new DataElementCollectionElement();
		dataElementCollectionElement.ReadFromReader(binarySerializationReader);
		return dataElementCollectionElement;
	}

	public static DataElementCollectionElement Deserialize(SerializationReader reader)
	{
		DataElementCollectionElement dataElementCollectionElement = new DataElementCollectionElement();
		dataElementCollectionElement.ReadFromReader(reader);
		return dataElementCollectionElement;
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
			return typeof(DataElementsElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(DataElementsElement))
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
