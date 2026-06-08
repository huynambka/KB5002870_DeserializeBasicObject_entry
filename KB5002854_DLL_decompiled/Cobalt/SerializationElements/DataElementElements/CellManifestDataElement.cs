using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class CellManifestDataElement : SerializationElementManual
{
	public static CellManifestDataElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CellManifestDataElement cellManifestDataElement = new CellManifestDataElement();
		cellManifestDataElement.ReadFromReader(new BinarySerializationReader(reader));
		return cellManifestDataElement;
	}

	public static CellManifestDataElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellManifestDataElement cellManifestDataElement = new CellManifestDataElement();
		cellManifestDataElement.ReadFromReader(binarySerializationReader);
		return cellManifestDataElement;
	}

	public static CellManifestDataElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellManifestDataElement cellManifestDataElement = new CellManifestDataElement();
		cellManifestDataElement.ReadFromReader(binarySerializationReader);
		return cellManifestDataElement;
	}

	public static CellManifestDataElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellManifestDataElement cellManifestDataElement = new CellManifestDataElement();
		cellManifestDataElement.ReadFromReader(binarySerializationReader);
		return cellManifestDataElement;
	}

	public static CellManifestDataElement Deserialize(SerializationReader reader)
	{
		CellManifestDataElement cellManifestDataElement = new CellManifestDataElement();
		cellManifestDataElement.ReadFromReader(reader);
		return cellManifestDataElement;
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
			return typeof(CurrentRevisionElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(CurrentRevisionElement))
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
