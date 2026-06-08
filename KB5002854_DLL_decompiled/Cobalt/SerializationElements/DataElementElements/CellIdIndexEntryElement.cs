using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.DataElementElements;

public class CellIdIndexEntryElement : SerializationElementManual
{
	public CellId CellId { get; set; }

	public DataElementId DataElementId { get; set; }

	public SerialNumber SerialNumber { get; set; }

	public static CellIdIndexEntryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		CellIdIndexEntryElement cellIdIndexEntryElement = new CellIdIndexEntryElement();
		cellIdIndexEntryElement.ReadFromReader(new BinarySerializationReader(reader));
		return cellIdIndexEntryElement;
	}

	public static CellIdIndexEntryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellIdIndexEntryElement cellIdIndexEntryElement = new CellIdIndexEntryElement();
		cellIdIndexEntryElement.ReadFromReader(binarySerializationReader);
		return cellIdIndexEntryElement;
	}

	public static CellIdIndexEntryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellIdIndexEntryElement cellIdIndexEntryElement = new CellIdIndexEntryElement();
		cellIdIndexEntryElement.ReadFromReader(binarySerializationReader);
		return cellIdIndexEntryElement;
	}

	public static CellIdIndexEntryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		CellIdIndexEntryElement cellIdIndexEntryElement = new CellIdIndexEntryElement();
		cellIdIndexEntryElement.ReadFromReader(binarySerializationReader);
		return cellIdIndexEntryElement;
	}

	public static CellIdIndexEntryElement Deserialize(SerializationReader reader)
	{
		CellIdIndexEntryElement cellIdIndexEntryElement = new CellIdIndexEntryElement();
		cellIdIndexEntryElement.ReadFromReader(reader);
		return cellIdIndexEntryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CellId = CellId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			DataElementId = DataElementId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				SerialNumber = SerialNumber.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		CellId.WriteToBinary(binaryWriter.BinaryWriter, CellId);
		DataElementId.WriteToBinary(binaryWriter.BinaryWriter, DataElementId);
		SerialNumber.WriteToBinary(binaryWriter.BinaryWriter, SerialNumber);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += CellId.GetBinarySerializedSize(CellId);
				num += DataElementId.GetBinarySerializedSize(DataElementId);
				return num + SerialNumber.GetBinarySerializedSize(SerialNumber);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
