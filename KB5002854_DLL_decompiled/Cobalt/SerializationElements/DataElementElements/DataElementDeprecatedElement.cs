using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class DataElementDeprecatedElement : SerializationElementManual
{
	public DataElementId Id { get; set; }

	public ulong ElementType { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public static DataElementDeprecatedElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementDeprecatedElement dataElementDeprecatedElement = new DataElementDeprecatedElement();
		dataElementDeprecatedElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementDeprecatedElement;
	}

	public static DataElementDeprecatedElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementDeprecatedElement dataElementDeprecatedElement = new DataElementDeprecatedElement();
		dataElementDeprecatedElement.ReadFromReader(binarySerializationReader);
		return dataElementDeprecatedElement;
	}

	public static DataElementDeprecatedElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementDeprecatedElement dataElementDeprecatedElement = new DataElementDeprecatedElement();
		dataElementDeprecatedElement.ReadFromReader(binarySerializationReader);
		return dataElementDeprecatedElement;
	}

	public static DataElementDeprecatedElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementDeprecatedElement dataElementDeprecatedElement = new DataElementDeprecatedElement();
		dataElementDeprecatedElement.ReadFromReader(binarySerializationReader);
		return dataElementDeprecatedElement;
	}

	public static DataElementDeprecatedElement Deserialize(SerializationReader reader)
	{
		DataElementDeprecatedElement dataElementDeprecatedElement = new DataElementDeprecatedElement();
		dataElementDeprecatedElement.ReadFromReader(reader);
		return dataElementDeprecatedElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Id = DataElementId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			ElementType = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				SerialNumber = SerialNumber.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, Id);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ElementType);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumber);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementId.GetBinarySerializedSize(Id);
				num += UInt64BinarySerializer.GetBinarySerializedSize(ElementType);
				return num + SerialNumber.GetBinarySerializedSize(SerialNumber);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
