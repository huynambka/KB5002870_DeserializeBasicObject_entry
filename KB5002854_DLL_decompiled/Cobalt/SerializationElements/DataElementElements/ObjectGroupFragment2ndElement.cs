using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class ObjectGroupFragment2ndElement : SerializationElementManual
{
	public DataElementId FragmentOf { get; set; }

	public SerialNumber SerialNumberOf { get; set; }

	public static ObjectGroupFragment2ndElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ObjectGroupFragment2ndElement objectGroupFragment2ndElement = new ObjectGroupFragment2ndElement();
		objectGroupFragment2ndElement.ReadFromReader(new BinarySerializationReader(reader));
		return objectGroupFragment2ndElement;
	}

	public static ObjectGroupFragment2ndElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragment2ndElement objectGroupFragment2ndElement = new ObjectGroupFragment2ndElement();
		objectGroupFragment2ndElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragment2ndElement;
	}

	public static ObjectGroupFragment2ndElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragment2ndElement objectGroupFragment2ndElement = new ObjectGroupFragment2ndElement();
		objectGroupFragment2ndElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragment2ndElement;
	}

	public static ObjectGroupFragment2ndElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ObjectGroupFragment2ndElement objectGroupFragment2ndElement = new ObjectGroupFragment2ndElement();
		objectGroupFragment2ndElement.ReadFromReader(binarySerializationReader);
		return objectGroupFragment2ndElement;
	}

	public static ObjectGroupFragment2ndElement Deserialize(SerializationReader reader)
	{
		ObjectGroupFragment2ndElement objectGroupFragment2ndElement = new ObjectGroupFragment2ndElement();
		objectGroupFragment2ndElement.ReadFromReader(reader);
		return objectGroupFragment2ndElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			FragmentOf = DataElementId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				SerialNumberOf = SerialNumber.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, FragmentOf);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumberOf);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(FragmentOf);
				return num + SerialNumber.GetBinarySerializedSize(SerialNumberOf);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 2:
			return typeof(ObjectGroupFragmentObjectsElement);
		case 8:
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
		if (childElementType == typeof(ObjectGroupFragmentObjectsElement))
		{
			return 2;
		}
		if (childElementType == typeof(DataElementHashElement))
		{
			return 8;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
