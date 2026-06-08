using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostBlobStoreDumpX;

public class SerializedHostBlobElementCustomTagFormat : SerializationElementManual
{
	public ulong HostBlobId { get; set; }

	public ulong Bsn { get; set; }

	public Atom Data { get; set; }

	public ulong ChangeFrequency { get; set; }

	public ulong Tag { get; set; }

	public bool IsDuplicate { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public static SerializedHostBlobElementCustomTagFormat Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		SerializedHostBlobElementCustomTagFormat serializedHostBlobElementCustomTagFormat = new SerializedHostBlobElementCustomTagFormat();
		serializedHostBlobElementCustomTagFormat.ReadFromReader(new BinarySerializationReader(reader));
		return serializedHostBlobElementCustomTagFormat;
	}

	public static SerializedHostBlobElementCustomTagFormat Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostBlobElementCustomTagFormat serializedHostBlobElementCustomTagFormat = new SerializedHostBlobElementCustomTagFormat();
		serializedHostBlobElementCustomTagFormat.ReadFromReader(binarySerializationReader);
		return serializedHostBlobElementCustomTagFormat;
	}

	public static SerializedHostBlobElementCustomTagFormat Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostBlobElementCustomTagFormat serializedHostBlobElementCustomTagFormat = new SerializedHostBlobElementCustomTagFormat();
		serializedHostBlobElementCustomTagFormat.ReadFromReader(binarySerializationReader);
		return serializedHostBlobElementCustomTagFormat;
	}

	public static SerializedHostBlobElementCustomTagFormat Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostBlobElementCustomTagFormat serializedHostBlobElementCustomTagFormat = new SerializedHostBlobElementCustomTagFormat();
		serializedHostBlobElementCustomTagFormat.ReadFromReader(binarySerializationReader);
		return serializedHostBlobElementCustomTagFormat;
	}

	public static SerializedHostBlobElementCustomTagFormat Deserialize(SerializationReader reader)
	{
		SerializedHostBlobElementCustomTagFormat serializedHostBlobElementCustomTagFormat = new SerializedHostBlobElementCustomTagFormat();
		serializedHostBlobElementCustomTagFormat.ReadFromReader(reader);
		return serializedHostBlobElementCustomTagFormat;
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
		HostBlobId = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Bsn = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Data = Atom.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ChangeFrequency = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Tag = UInt64BinarySerializer.ReadFromBinary(reader);
		if (bitReader.CanRead(1, positionEndOfItems))
		{
			IsDuplicate = bitReader.ReadBits(1) != 0;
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
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, HostBlobId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Bsn);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Data);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ChangeFrequency);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Tag);
		bitWriter.WriteBits((ulong)(IsDuplicate ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(HostBlobId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(Bsn);
				num += Atom.GetBinarySerializedSize(Data);
				num += UInt64BinarySerializer.GetBinarySerializedSize(ChangeFrequency);
				num += UInt64BinarySerializer.GetBinarySerializedSize(Tag);
				return num + 1;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
