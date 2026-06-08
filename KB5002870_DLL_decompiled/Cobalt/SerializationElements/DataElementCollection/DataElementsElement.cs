using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.DataElementElements;

namespace Cobalt.SerializationElements.DataElementCollection;

public class DataElementsElement : SerializationElementManual
{
	public static DataElementsElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementsElement dataElementsElement = new DataElementsElement();
		dataElementsElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementsElement;
	}

	public static DataElementsElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementsElement dataElementsElement = new DataElementsElement();
		dataElementsElement.ReadFromReader(binarySerializationReader);
		return dataElementsElement;
	}

	public static DataElementsElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementsElement dataElementsElement = new DataElementsElement();
		dataElementsElement.ReadFromReader(binarySerializationReader);
		return dataElementsElement;
	}

	public static DataElementsElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementsElement dataElementsElement = new DataElementsElement();
		dataElementsElement.ReadFromReader(binarySerializationReader);
		return dataElementsElement;
	}

	public static DataElementsElement Deserialize(SerializationReader reader)
	{
		DataElementsElement dataElementsElement = new DataElementsElement();
		dataElementsElement.ReadFromReader(reader);
		return dataElementsElement;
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
			return typeof(DataElementSerializationElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(DataElementSerializationElement))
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
