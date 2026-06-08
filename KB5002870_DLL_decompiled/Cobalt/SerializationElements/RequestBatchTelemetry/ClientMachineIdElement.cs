using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class ClientMachineIdElement : SerializationElementManual
{
	public ArrayGuid ClientMachineId { get; set; }

	public static ClientMachineIdElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ClientMachineIdElement clientMachineIdElement = new ClientMachineIdElement();
		clientMachineIdElement.ReadFromReader(new BinarySerializationReader(reader));
		return clientMachineIdElement;
	}

	public static ClientMachineIdElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ClientMachineIdElement clientMachineIdElement = new ClientMachineIdElement();
		clientMachineIdElement.ReadFromReader(binarySerializationReader);
		return clientMachineIdElement;
	}

	public static ClientMachineIdElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ClientMachineIdElement clientMachineIdElement = new ClientMachineIdElement();
		clientMachineIdElement.ReadFromReader(binarySerializationReader);
		return clientMachineIdElement;
	}

	public static ClientMachineIdElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ClientMachineIdElement clientMachineIdElement = new ClientMachineIdElement();
		clientMachineIdElement.ReadFromReader(binarySerializationReader);
		return clientMachineIdElement;
	}

	public static ClientMachineIdElement Deserialize(SerializationReader reader)
	{
		ClientMachineIdElement clientMachineIdElement = new ClientMachineIdElement();
		clientMachineIdElement.ReadFromReader(reader);
		return clientMachineIdElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			ClientMachineId = ArrayGuid.ReadFromBinary(reader);
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClientMachineId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		if (itemGroupId == 0)
		{
			ulong num = 0uL;
			return checked(num + ArrayGuid.GetBinarySerializedSize(ClientMachineId));
		}
		throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
	}
}
