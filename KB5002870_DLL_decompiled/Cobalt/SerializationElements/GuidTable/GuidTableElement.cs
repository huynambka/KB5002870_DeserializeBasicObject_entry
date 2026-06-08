using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.GuidTable;

public class GuidTableElement : SerializationElementManual
{
	public static GuidTableElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		GuidTableElement guidTableElement = new GuidTableElement();
		guidTableElement.ReadFromReader(new BinarySerializationReader(reader));
		return guidTableElement;
	}

	public static GuidTableElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GuidTableElement guidTableElement = new GuidTableElement();
		guidTableElement.ReadFromReader(binarySerializationReader);
		return guidTableElement;
	}

	public static GuidTableElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GuidTableElement guidTableElement = new GuidTableElement();
		guidTableElement.ReadFromReader(binarySerializationReader);
		return guidTableElement;
	}

	public static GuidTableElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GuidTableElement guidTableElement = new GuidTableElement();
		guidTableElement.ReadFromReader(binarySerializationReader);
		return guidTableElement;
	}

	public static GuidTableElement Deserialize(SerializationReader reader)
	{
		GuidTableElement guidTableElement = new GuidTableElement();
		guidTableElement.ReadFromReader(reader);
		return guidTableElement;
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
			return typeof(GuidTableEntryElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(GuidTableEntryElement))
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
