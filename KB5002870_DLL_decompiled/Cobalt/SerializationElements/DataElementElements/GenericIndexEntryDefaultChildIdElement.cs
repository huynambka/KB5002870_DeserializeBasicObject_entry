using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class GenericIndexEntryDefaultChildIdElement : SerializationElementManual
{
	public DataElementGraphNodeId SourceNodeId { get; set; }

	public DataElementGraphNodeId TargetNodeId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public IndexNodeType Type { get; set; }

	public static GenericIndexEntryDefaultChildIdElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		GenericIndexEntryDefaultChildIdElement genericIndexEntryDefaultChildIdElement = new GenericIndexEntryDefaultChildIdElement();
		genericIndexEntryDefaultChildIdElement.ReadFromReader(new BinarySerializationReader(reader));
		return genericIndexEntryDefaultChildIdElement;
	}

	public static GenericIndexEntryDefaultChildIdElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenericIndexEntryDefaultChildIdElement genericIndexEntryDefaultChildIdElement = new GenericIndexEntryDefaultChildIdElement();
		genericIndexEntryDefaultChildIdElement.ReadFromReader(binarySerializationReader);
		return genericIndexEntryDefaultChildIdElement;
	}

	public static GenericIndexEntryDefaultChildIdElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenericIndexEntryDefaultChildIdElement genericIndexEntryDefaultChildIdElement = new GenericIndexEntryDefaultChildIdElement();
		genericIndexEntryDefaultChildIdElement.ReadFromReader(binarySerializationReader);
		return genericIndexEntryDefaultChildIdElement;
	}

	public static GenericIndexEntryDefaultChildIdElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenericIndexEntryDefaultChildIdElement genericIndexEntryDefaultChildIdElement = new GenericIndexEntryDefaultChildIdElement();
		genericIndexEntryDefaultChildIdElement.ReadFromReader(binarySerializationReader);
		return genericIndexEntryDefaultChildIdElement;
	}

	public static GenericIndexEntryDefaultChildIdElement Deserialize(SerializationReader reader)
	{
		GenericIndexEntryDefaultChildIdElement genericIndexEntryDefaultChildIdElement = new GenericIndexEntryDefaultChildIdElement();
		genericIndexEntryDefaultChildIdElement.ReadFromReader(reader);
		return genericIndexEntryDefaultChildIdElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		SourceNodeId = DataElementGraphNodeId.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		TargetNodeId = DataElementGraphNodeId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			SerialNumber = SerialNumber.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Type = (IndexNodeType)UInt32BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		DataElementGraphNodeId.WriteToBinary(binaryWriter.BinaryWriter, SourceNodeId);
		DataElementGraphNodeId.WriteToBinary(binaryWriter.BinaryWriter, TargetNodeId);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumber);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)Type);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += DataElementGraphNodeId.GetBinarySerializedSize(SourceNodeId);
				num += DataElementGraphNodeId.GetBinarySerializedSize(TargetNodeId);
				num += SerialNumber.GetBinarySerializedSize(SerialNumber);
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)Type));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
