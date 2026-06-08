using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class ConvertExclusiveLockToSchemaLockRequestTelemetryElement : SerializationElementManual
{
	public LockId ExclusiveLockId { get; set; }

	public ArrayGuid ClientId { get; set; }

	public static ConvertExclusiveLockToSchemaLockRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ConvertExclusiveLockToSchemaLockRequestTelemetryElement convertExclusiveLockToSchemaLockRequestTelemetryElement = new ConvertExclusiveLockToSchemaLockRequestTelemetryElement();
		convertExclusiveLockToSchemaLockRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return convertExclusiveLockToSchemaLockRequestTelemetryElement;
	}

	public static ConvertExclusiveLockToSchemaLockRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertExclusiveLockToSchemaLockRequestTelemetryElement convertExclusiveLockToSchemaLockRequestTelemetryElement = new ConvertExclusiveLockToSchemaLockRequestTelemetryElement();
		convertExclusiveLockToSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertExclusiveLockToSchemaLockRequestTelemetryElement;
	}

	public static ConvertExclusiveLockToSchemaLockRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertExclusiveLockToSchemaLockRequestTelemetryElement convertExclusiveLockToSchemaLockRequestTelemetryElement = new ConvertExclusiveLockToSchemaLockRequestTelemetryElement();
		convertExclusiveLockToSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertExclusiveLockToSchemaLockRequestTelemetryElement;
	}

	public static ConvertExclusiveLockToSchemaLockRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertExclusiveLockToSchemaLockRequestTelemetryElement convertExclusiveLockToSchemaLockRequestTelemetryElement = new ConvertExclusiveLockToSchemaLockRequestTelemetryElement();
		convertExclusiveLockToSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertExclusiveLockToSchemaLockRequestTelemetryElement;
	}

	public static ConvertExclusiveLockToSchemaLockRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		ConvertExclusiveLockToSchemaLockRequestTelemetryElement convertExclusiveLockToSchemaLockRequestTelemetryElement = new ConvertExclusiveLockToSchemaLockRequestTelemetryElement();
		convertExclusiveLockToSchemaLockRequestTelemetryElement.ReadFromReader(reader);
		return convertExclusiveLockToSchemaLockRequestTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			ExclusiveLockId = LockId.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ClientId = ArrayGuid.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		LockId.WriteToBinary(binaryWriter.BinaryWriter, ExclusiveLockId);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClientId);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += LockId.GetBinarySerializedSize(ExclusiveLockId);
				return num + ArrayGuid.GetBinarySerializedSize(ClientId);
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
