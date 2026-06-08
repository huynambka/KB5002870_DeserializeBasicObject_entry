using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.LocalHostBlobStore;

public class SerializedHostStoreElement : SerializationElementManual
{
	public ulong NextBlobId { get; set; }

	public ulong NextBsnAllocator { get; set; }

	public ulong CurrentStoreBsn { get; set; }

	public static SerializedHostStoreElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		SerializedHostStoreElement serializedHostStoreElement = new SerializedHostStoreElement();
		serializedHostStoreElement.ReadFromReader(new BinarySerializationReader(reader));
		return serializedHostStoreElement;
	}

	public static SerializedHostStoreElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostStoreElement serializedHostStoreElement = new SerializedHostStoreElement();
		serializedHostStoreElement.ReadFromReader(binarySerializationReader);
		return serializedHostStoreElement;
	}

	public static SerializedHostStoreElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostStoreElement serializedHostStoreElement = new SerializedHostStoreElement();
		serializedHostStoreElement.ReadFromReader(binarySerializationReader);
		return serializedHostStoreElement;
	}

	public static SerializedHostStoreElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		SerializedHostStoreElement serializedHostStoreElement = new SerializedHostStoreElement();
		serializedHostStoreElement.ReadFromReader(binarySerializationReader);
		return serializedHostStoreElement;
	}

	public static SerializedHostStoreElement Deserialize(SerializationReader reader)
	{
		SerializedHostStoreElement serializedHostStoreElement = new SerializedHostStoreElement();
		serializedHostStoreElement.ReadFromReader(reader);
		return serializedHostStoreElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		NextBlobId = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			NextBsnAllocator = UInt64BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				CurrentStoreBsn = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NextBlobId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, NextBsnAllocator);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CurrentStoreBsn);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(NextBlobId);
				num += UInt64BinarySerializer.GetBinarySerializedSize(NextBsnAllocator);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(CurrentStoreBsn);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(SerializedHostStoreElement);
		case 2:
			return typeof(SerializedHostBlobElementCustomTagFormat);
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
		if (childElementType == typeof(SerializedHostStoreElement))
		{
			return 1;
		}
		if (childElementType == typeof(SerializedHostBlobElementCustomTagFormat))
		{
			return 2;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
