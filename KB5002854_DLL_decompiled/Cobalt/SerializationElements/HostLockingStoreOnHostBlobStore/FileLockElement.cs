using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostLockingStoreOnHostBlobStore;

public class FileLockElement : SerializationElementManual
{
	public LockId LockId { get; set; }

	public uint Type { get; set; }

	public ulong Timeout { get; set; }

	public string UserName { get; set; }

	public static FileLockElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		FileLockElement fileLockElement = new FileLockElement();
		fileLockElement.ReadFromReader(new BinarySerializationReader(reader));
		return fileLockElement;
	}

	public static FileLockElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileLockElement fileLockElement = new FileLockElement();
		fileLockElement.ReadFromReader(binarySerializationReader);
		return fileLockElement;
	}

	public static FileLockElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileLockElement fileLockElement = new FileLockElement();
		fileLockElement.ReadFromReader(binarySerializationReader);
		return fileLockElement;
	}

	public static FileLockElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		FileLockElement fileLockElement = new FileLockElement();
		fileLockElement.ReadFromReader(binarySerializationReader);
		return fileLockElement;
	}

	public static FileLockElement Deserialize(SerializationReader reader)
	{
		FileLockElement fileLockElement = new FileLockElement();
		fileLockElement.ReadFromReader(reader);
		return fileLockElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		LockId = LockId.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		Type = UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			Timeout = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				UserName = StringBinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		LockId.WriteToBinary(binaryWriter.BinaryWriter, LockId);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Type);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Timeout);
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, UserName);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += LockId.GetBinarySerializedSize(LockId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(Type);
				num += UInt64BinarySerializer.GetBinarySerializedSize(Timeout);
				return num + StringBinarySerializer.GetBinarySerializedSize(UserName);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
