using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;
using Cobalt.SerializationElements.GuidTable;

namespace Cobalt.SerializationElements.IdCompressionInfo;

public class IdCompressionInfoElement : SerializationElementManual
{
	public ArrayGuid PrimaryAllocationGuid { get; set; }

	public ulong PrimaryAllocationInteger { get; set; }

	public ArrayGuid SecondaryAllocationGuid { get; set; }

	public ulong SecondaryAllocationInteger { get; set; }

	public static IdCompressionInfoElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		IdCompressionInfoElement idCompressionInfoElement = new IdCompressionInfoElement();
		idCompressionInfoElement.ReadFromReader(new BinarySerializationReader(reader));
		return idCompressionInfoElement;
	}

	public static IdCompressionInfoElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IdCompressionInfoElement idCompressionInfoElement = new IdCompressionInfoElement();
		idCompressionInfoElement.ReadFromReader(binarySerializationReader);
		return idCompressionInfoElement;
	}

	public static IdCompressionInfoElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IdCompressionInfoElement idCompressionInfoElement = new IdCompressionInfoElement();
		idCompressionInfoElement.ReadFromReader(binarySerializationReader);
		return idCompressionInfoElement;
	}

	public static IdCompressionInfoElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		IdCompressionInfoElement idCompressionInfoElement = new IdCompressionInfoElement();
		idCompressionInfoElement.ReadFromReader(binarySerializationReader);
		return idCompressionInfoElement;
	}

	public static IdCompressionInfoElement Deserialize(SerializationReader reader)
	{
		IdCompressionInfoElement idCompressionInfoElement = new IdCompressionInfoElement();
		idCompressionInfoElement.ReadFromReader(reader);
		return idCompressionInfoElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PrimaryAllocationGuid = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		PrimaryAllocationInteger = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			SecondaryAllocationGuid = ArrayGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				SecondaryAllocationInteger = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, PrimaryAllocationGuid);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, PrimaryAllocationInteger);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, SecondaryAllocationGuid);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, SecondaryAllocationInteger);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ArrayGuid.GetBinarySerializedSize(PrimaryAllocationGuid);
				num += UInt64BinarySerializer.GetBinarySerializedSize(PrimaryAllocationInteger);
				num += ArrayGuid.GetBinarySerializedSize(SecondaryAllocationGuid);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(SecondaryAllocationInteger);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(GuidTableElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(GuidTableElement))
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
