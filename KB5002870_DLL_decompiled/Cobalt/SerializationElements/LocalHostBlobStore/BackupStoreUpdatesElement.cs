using System;
using System.Collections.Generic;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BinarySerialization;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.LocalHostBlobStore;

public class BackupStoreUpdatesElement : SerializationElementAuto
{
	public ISet<ulong> PendingDeletes { get; set; }

	public bool PendingDeleteAllExistingState { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public List<HostBlobStore.Blob> PendingBlobs { get; set; }

	public static BackupStoreUpdatesElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		BackupStoreUpdatesElement backupStoreUpdatesElement = new BackupStoreUpdatesElement();
		backupStoreUpdatesElement.ReadFromReader(new BinarySerializationReader(reader));
		return backupStoreUpdatesElement;
	}

	public static BackupStoreUpdatesElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BackupStoreUpdatesElement backupStoreUpdatesElement = new BackupStoreUpdatesElement();
		backupStoreUpdatesElement.ReadFromReader(binarySerializationReader);
		return backupStoreUpdatesElement;
	}

	public static BackupStoreUpdatesElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BackupStoreUpdatesElement backupStoreUpdatesElement = new BackupStoreUpdatesElement();
		backupStoreUpdatesElement.ReadFromReader(binarySerializationReader);
		return backupStoreUpdatesElement;
	}

	public static BackupStoreUpdatesElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		BackupStoreUpdatesElement backupStoreUpdatesElement = new BackupStoreUpdatesElement();
		backupStoreUpdatesElement.ReadFromReader(binarySerializationReader);
		return backupStoreUpdatesElement;
	}

	public static BackupStoreUpdatesElement Deserialize(SerializationReader reader)
	{
		BackupStoreUpdatesElement backupStoreUpdatesElement = new BackupStoreUpdatesElement();
		backupStoreUpdatesElement.ReadFromReader(reader);
		return backupStoreUpdatesElement;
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
		int num = Primitives.ReadInt32Count(reader);
		PendingDeletes = new HashSet<ulong>();
		for (int i = 0; i < num; i = checked(i + 1))
		{
			ulong item = UInt64BinarySerializer.ReadFromBinary(reader);
			PendingDeletes.Add(item);
		}
		if (bitReader.CanRead(1, positionEndOfItems))
		{
			PendingDeleteAllExistingState = bitReader.ReadBits(1) != 0;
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
		if (PendingDeletes != null)
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, checked((ulong)PendingDeletes.Count));
			foreach (ulong pendingDelete in PendingDeletes)
			{
				UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, pendingDelete);
			}
		}
		else
		{
			UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, 0uL);
		}
		bitWriter.WriteBits((ulong)(PendingDeleteAllExistingState ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
		if (PendingBlobs == null)
		{
			return;
		}
		foreach (HostBlobStore.Blob pendingBlob in PendingBlobs)
		{
			pendingBlob.Serialize(writer, 1);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				if (PendingDeletes != null)
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize((ulong)PendingDeletes.Count);
					foreach (ulong pendingDelete in PendingDeletes)
					{
						num += UInt64BinarySerializer.GetBinarySerializedSize(pendingDelete);
					}
				}
				else
				{
					num += UInt64BinarySerializer.GetBinarySerializedSize(0uL);
				}
				return num + 1;
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			int elementId = serializationReader.ElementId;
			if (elementId == 1)
			{
				if (PendingBlobs == null)
				{
					PendingBlobs = new List<HostBlobStore.Blob>();
				}
				HostBlobStore.Blob blob = HostBlobStore.Blob.Deserialize(serializationReader);
				if (blob != null)
				{
					PendingBlobs.Add(blob);
				}
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(DelayLoadedSerializationElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(DelayLoadedSerializationElement))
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
