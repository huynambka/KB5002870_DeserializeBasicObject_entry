using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.HostLockingStoreOnHostBlobStore;

public class ClientTimeoutElement : SerializationElementManual
{
	public ArrayGuid ClientId { get; set; }

	public ulong Timeout { get; set; }

	public static ClientTimeoutElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ClientTimeoutElement clientTimeoutElement = new ClientTimeoutElement();
		clientTimeoutElement.ReadFromReader(new BinarySerializationReader(reader));
		return clientTimeoutElement;
	}

	public static ClientTimeoutElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ClientTimeoutElement clientTimeoutElement = new ClientTimeoutElement();
		clientTimeoutElement.ReadFromReader(binarySerializationReader);
		return clientTimeoutElement;
	}

	public static ClientTimeoutElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ClientTimeoutElement clientTimeoutElement = new ClientTimeoutElement();
		clientTimeoutElement.ReadFromReader(binarySerializationReader);
		return clientTimeoutElement;
	}

	public static ClientTimeoutElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ClientTimeoutElement clientTimeoutElement = new ClientTimeoutElement();
		clientTimeoutElement.ReadFromReader(binarySerializationReader);
		return clientTimeoutElement;
	}

	public static ClientTimeoutElement Deserialize(SerializationReader reader)
	{
		ClientTimeoutElement clientTimeoutElement = new ClientTimeoutElement();
		clientTimeoutElement.ReadFromReader(reader);
		return clientTimeoutElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			ClientId = ArrayGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Timeout = UInt64BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClientId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, Timeout);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				return num + UInt64BinarySerializer.GetBinarySerializedSize(Timeout);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
