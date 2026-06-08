using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class GenericIndexEntryElement : SerializationElementManual
{
	public DataElementGraphNodeId SourceNodeId { get; set; }

	public DataElementGraphNodeId TargetNodeId { get; set; }

	public BinaryId EdgeId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public IndexNodeType Type { get; set; }

	public static GenericIndexEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		GenericIndexEntryElement genericIndexEntryElement = new GenericIndexEntryElement();
		genericIndexEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return genericIndexEntryElement;
	}

	public static GenericIndexEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenericIndexEntryElement genericIndexEntryElement = new GenericIndexEntryElement();
		genericIndexEntryElement.ReadFromReader(binarySerializationReader);
		return genericIndexEntryElement;
	}

	public static GenericIndexEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenericIndexEntryElement genericIndexEntryElement = new GenericIndexEntryElement();
		genericIndexEntryElement.ReadFromReader(binarySerializationReader);
		return genericIndexEntryElement;
	}

	public static GenericIndexEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GenericIndexEntryElement genericIndexEntryElement = new GenericIndexEntryElement();
		genericIndexEntryElement.ReadFromReader(binarySerializationReader);
		return genericIndexEntryElement;
	}

	public static GenericIndexEntryElement Deserialize(SerializationReader reader)
	{
		GenericIndexEntryElement genericIndexEntryElement = new GenericIndexEntryElement();
		genericIndexEntryElement.ReadFromReader(reader);
		return genericIndexEntryElement;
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
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		EdgeId = BinaryId.ReadFromBinary(reader);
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
		BinaryId.WriteToBinary(binaryWriter.BinaryWriter, EdgeId);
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
				num += BinaryId.GetBinarySerializedSize(EdgeId);
				num += SerialNumber.GetBinarySerializedSize(SerialNumber);
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)Type));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
