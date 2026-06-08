using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;
using Cobalt.SerializationElements.IdCompressionInfo;

namespace Cobalt.SerializationElements.HostBlob;

public class HostBlobElement : SerializationElementManual
{
	public ulong Frequency { get; set; }

	public ulong Tag { get; set; }

	public ulong TargetSize { get; set; }

	public ulong HostBlobId { get; set; }

	public ulong WriteCorrelationId { get; set; }

	public bool FromMultiSessionUpdate { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public static HostBlobElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		HostBlobElement hostBlobElement = new HostBlobElement();
		hostBlobElement.ReadFromReader(new BinarySerializationReader(reader));
		return hostBlobElement;
	}

	public static HostBlobElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HostBlobElement hostBlobElement = new HostBlobElement();
		hostBlobElement.ReadFromReader(binarySerializationReader);
		return hostBlobElement;
	}

	public static HostBlobElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HostBlobElement hostBlobElement = new HostBlobElement();
		hostBlobElement.ReadFromReader(binarySerializationReader);
		return hostBlobElement;
	}

	public static HostBlobElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HostBlobElement hostBlobElement = new HostBlobElement();
		hostBlobElement.ReadFromReader(binarySerializationReader);
		return hostBlobElement;
	}

	public static HostBlobElement Deserialize(SerializationReader reader)
	{
		HostBlobElement hostBlobElement = new HostBlobElement();
		hostBlobElement.ReadFromReader(reader);
		return hostBlobElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0)
		{
			return;
		}
		BitReader bitReader = new BitReader(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Frequency = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Tag = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		TargetSize = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		HostBlobId = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		WriteCorrelationId = UInt64BinarySerializer.ReadFromBinary(reader);
		if (bitReader.CanRead(1, positionEndOfItems))
		{
			FromMultiSessionUpdate = bitReader.ReadBits(1) != 0;
			if (bitReader.CanRead(7, positionEndOfItems))
			{
				ReservedMustBeZero = bitReader.ReadBits(7);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Frequency);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Tag);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, TargetSize);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, HostBlobId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, WriteCorrelationId);
		bitWriter.WriteBits((ulong)(FromMultiSessionUpdate ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(Frequency);
				num += UInt64BinarySerializer.GetBinarySerializedSize(Tag);
				num += UInt64BinarySerializer.GetBinarySerializedSize(TargetSize);
				num += UInt64BinarySerializer.GetBinarySerializedSize(HostBlobId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(WriteCorrelationId);
				return num + 1;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 2:
			return typeof(ContainedBlobsElement);
		case 4:
			return typeof(IdCompressionInfoElement);
		case 5:
			return typeof(BlackBox.BlackBoxRootElement);
		case 6:
			return typeof(StoreMapSerializationElement);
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
		if (childElementType == typeof(ContainedBlobsElement))
		{
			return 2;
		}
		if (childElementType == typeof(IdCompressionInfoElement))
		{
			return 4;
		}
		if (childElementType == typeof(BlackBox.BlackBoxRootElement))
		{
			return 5;
		}
		if (childElementType == typeof(StoreMapSerializationElement))
		{
			return 6;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
