using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.LocalHostBlobStore;

public class SerializedHostBlobElementCustomTagFormat : SerializationElementManual
{
	public ulong HostBlobId { get; set; }

	public ulong Bsn { get; set; }

	public Atom Data { get; set; }

	public BlobChangeFrequency ChangeFrequency { get; set; }

	public ulong Tag { get; set; }

	public BlobCommitType CommitType { get; set; }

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
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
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
		ChangeFrequency = (BlobChangeFrequency)UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			Tag = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				CommitType = (BlobCommitType)checked((int)UInt32BinarySerializer.ReadFromBinary(reader));
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, HostBlobId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Bsn);
		Atom.WriteToBinary(binaryWriter.BinaryWriter, Data);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)ChangeFrequency);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Tag);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((uint)CommitType));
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
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)ChangeFrequency));
				num += UInt64BinarySerializer.GetBinarySerializedSize(Tag);
				return num + UInt32BinarySerializer.GetBinarySerializedSize((uint)CommitType);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
