using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.BitTwiddle;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostBlobStoreDumpX;

public class HostStoreElement : SerializationElementAuto
{
	public ulong WaterlineBsn { get; set; }

	public ulong CurrentStoreBsn { get; set; }

	public ulong MultiSessionCurrentStoreBsn { get; set; }

	public bool IncludesMultiSessionState { get; set; }

	public ulong ReservedMustBeZero { get; set; }

	public ArrayGuid UniqueId { get; set; }

	public SerializedHostStoreBlobsElement HostBlobs { get; set; }

	public static HostStoreElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		HostStoreElement hostStoreElement = new HostStoreElement();
		hostStoreElement.ReadFromReader(new BinarySerializationReader(reader));
		return hostStoreElement;
	}

	public static HostStoreElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HostStoreElement hostStoreElement = new HostStoreElement();
		hostStoreElement.ReadFromReader(binarySerializationReader);
		return hostStoreElement;
	}

	public static HostStoreElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HostStoreElement hostStoreElement = new HostStoreElement();
		hostStoreElement.ReadFromReader(binarySerializationReader);
		return hostStoreElement;
	}

	public static HostStoreElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		HostStoreElement hostStoreElement = new HostStoreElement();
		hostStoreElement.ReadFromReader(binarySerializationReader);
		return hostStoreElement;
	}

	public static HostStoreElement Deserialize(SerializationReader reader)
	{
		HostStoreElement hostStoreElement = new HostStoreElement();
		hostStoreElement.ReadFromReader(reader);
		return hostStoreElement;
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
		WaterlineBsn = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		CurrentStoreBsn = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		MultiSessionCurrentStoreBsn = UInt64BinarySerializer.ReadFromBinary(reader);
		if (!bitReader.CanRead(1, positionEndOfItems))
		{
			return;
		}
		IncludesMultiSessionState = bitReader.ReadBits(1) != 0;
		if (bitReader.CanRead(7, positionEndOfItems))
		{
			ReservedMustBeZero = bitReader.ReadBits(7);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				UniqueId = ArrayGuid.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		BitWriter bitWriter = new BitWriter(binaryWriter.BinaryWriter);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, WaterlineBsn);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, CurrentStoreBsn);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, MultiSessionCurrentStoreBsn);
		bitWriter.WriteBits((ulong)(IncludesMultiSessionState ? 1 : 0), 1);
		bitWriter.WriteBits(ReservedMustBeZero, 7);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, UniqueId);
		if (HostBlobs != null)
		{
			writer.Write(HostBlobs, 1);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt64BinarySerializer.GetBinarySerializedSize(WaterlineBsn);
				num += UInt64BinarySerializer.GetBinarySerializedSize(CurrentStoreBsn);
				num += UInt64BinarySerializer.GetBinarySerializedSize(MultiSessionCurrentStoreBsn);
				num += ArrayGuid.GetBinarySerializedSize(UniqueId);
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
				HostBlobs = SerializedHostStoreBlobsElement.Deserialize(serializationReader);
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		if (childElementId == 1)
		{
			return typeof(SerializedHostStoreBlobsElement);
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return null;
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (childElementType == typeof(SerializedHostStoreBlobsElement))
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
