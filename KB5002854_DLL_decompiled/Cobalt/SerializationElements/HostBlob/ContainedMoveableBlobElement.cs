using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostBlob;

public class ContainedMoveableBlobElement : SerializationElementManual
{
	public BinaryId BlobIdExtendedGuid { get; set; }

	public ulong BlobSequenceNumber { get; set; }

	public ulong BlobType { get; set; }

	public ulong BlobChangeFrequency { get; set; }

	public ulong BlobTag { get; set; }

	public Atom Data { get; set; }

	public ulong BlobIdInteger { get; set; }

	public ulong WriteCorrelationId { get; set; }

	public bool FromMultiSessionUpdate { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public ulong LocalityId { get; set; }

	public static ContainedMoveableBlobElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ContainedMoveableBlobElement containedMoveableBlobElement = new ContainedMoveableBlobElement();
		containedMoveableBlobElement.ReadFromReader(new BinarySerializationReader(reader));
		return containedMoveableBlobElement;
	}

	public static ContainedMoveableBlobElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ContainedMoveableBlobElement containedMoveableBlobElement = new ContainedMoveableBlobElement();
		containedMoveableBlobElement.ReadFromReader(binarySerializationReader);
		return containedMoveableBlobElement;
	}

	public static ContainedMoveableBlobElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ContainedMoveableBlobElement containedMoveableBlobElement = new ContainedMoveableBlobElement();
		containedMoveableBlobElement.ReadFromReader(binarySerializationReader);
		return containedMoveableBlobElement;
	}

	public static ContainedMoveableBlobElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ContainedMoveableBlobElement containedMoveableBlobElement = new ContainedMoveableBlobElement();
		containedMoveableBlobElement.ReadFromReader(binarySerializationReader);
		return containedMoveableBlobElement;
	}

	public static ContainedMoveableBlobElement Deserialize(SerializationReader reader)
	{
		ContainedMoveableBlobElement containedMoveableBlobElement = new ContainedMoveableBlobElement();
		containedMoveableBlobElement.ReadFromReader(reader);
		return containedMoveableBlobElement;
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
		BlobIdExtendedGuid = BinaryId.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		BlobSequenceNumber = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		BlobType = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		BlobChangeFrequency = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		BlobTag = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Data = Atom.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		BlobIdInteger = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		WriteCorrelationId = UInt64BinarySerializer.ReadFromBinary(reader);
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		FromMultiSessionUpdate = bitReader.ReadBits(1) != 0;
		if (bitReader.CanRead(7, positionEndOfItems))
		{
			ReservedMustBeZero = bitReader.ReadBits(7);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				LocalityId = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		BinaryId.WriteToBinary(binaryWriter.BinaryWriter, BlobIdExtendedGuid);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BlobSequenceNumber);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BlobType);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BlobChangeFrequency);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BlobTag);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Data);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, BlobIdInteger);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, WriteCorrelationId);
		bitWriter.WriteBits((ulong)(FromMultiSessionUpdate ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, LocalityId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += BinaryId.GetBinarySerializedSize(BlobIdExtendedGuid);
				num += UInt64BinarySerializer.GetBinarySerializedSize(BlobSequenceNumber);
				num += UInt64BinarySerializer.GetBinarySerializedSize(BlobType);
				num += UInt64BinarySerializer.GetBinarySerializedSize(BlobChangeFrequency);
				num += UInt64BinarySerializer.GetBinarySerializedSize(BlobTag);
				num += Atom.GetBinarySerializedSize(Data);
				num += UInt64BinarySerializer.GetBinarySerializedSize(BlobIdInteger);
				num += UInt64BinarySerializer.GetBinarySerializedSize(WriteCorrelationId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(LocalityId);
				return num + 1;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
