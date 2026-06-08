using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class DataElementInfoElement : SerializationElementManual
{
	public DataElementGraphNodeId Id { get; set; }

	public ulong Type { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public static DataElementInfoElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		DataElementInfoElement dataElementInfoElement = new DataElementInfoElement();
		dataElementInfoElement.ReadFromReader(new BinarySerializationReader(reader));
		return dataElementInfoElement;
	}

	public static DataElementInfoElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementInfoElement dataElementInfoElement = new DataElementInfoElement();
		dataElementInfoElement.ReadFromReader(binarySerializationReader);
		return dataElementInfoElement;
	}

	public static DataElementInfoElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementInfoElement dataElementInfoElement = new DataElementInfoElement();
		dataElementInfoElement.ReadFromReader(binarySerializationReader);
		return dataElementInfoElement;
	}

	public static DataElementInfoElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		DataElementInfoElement dataElementInfoElement = new DataElementInfoElement();
		dataElementInfoElement.ReadFromReader(binarySerializationReader);
		return dataElementInfoElement;
	}

	public static DataElementInfoElement Deserialize(SerializationReader reader)
	{
		DataElementInfoElement dataElementInfoElement = new DataElementInfoElement();
		dataElementInfoElement.ReadFromReader(reader);
		return dataElementInfoElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Id = DataElementGraphNodeId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			Type = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				SerialNumber = SerialNumber.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementGraphNodeId.WriteToBinary(binaryWriter.BinaryWriter, Id);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Type);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumber);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementGraphNodeId.GetBinarySerializedSize(Id);
				num += UInt64BinarySerializer.GetBinarySerializedSize(Type);
				return num + SerialNumber.GetBinarySerializedSize(SerialNumber);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
