using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class ConvertCoauthLockToExclusiveLockRequestTelemetryElement : SerializationElementManual
{
	public LockId ExclusiveLockId { get; set; }

	public ArrayGuid ClientId { get; set; }

	public static ConvertCoauthLockToExclusiveLockRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ConvertCoauthLockToExclusiveLockRequestTelemetryElement convertCoauthLockToExclusiveLockRequestTelemetryElement = new ConvertCoauthLockToExclusiveLockRequestTelemetryElement();
		convertCoauthLockToExclusiveLockRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return convertCoauthLockToExclusiveLockRequestTelemetryElement;
	}

	public static ConvertCoauthLockToExclusiveLockRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertCoauthLockToExclusiveLockRequestTelemetryElement convertCoauthLockToExclusiveLockRequestTelemetryElement = new ConvertCoauthLockToExclusiveLockRequestTelemetryElement();
		convertCoauthLockToExclusiveLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertCoauthLockToExclusiveLockRequestTelemetryElement;
	}

	public static ConvertCoauthLockToExclusiveLockRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertCoauthLockToExclusiveLockRequestTelemetryElement convertCoauthLockToExclusiveLockRequestTelemetryElement = new ConvertCoauthLockToExclusiveLockRequestTelemetryElement();
		convertCoauthLockToExclusiveLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertCoauthLockToExclusiveLockRequestTelemetryElement;
	}

	public static ConvertCoauthLockToExclusiveLockRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertCoauthLockToExclusiveLockRequestTelemetryElement convertCoauthLockToExclusiveLockRequestTelemetryElement = new ConvertCoauthLockToExclusiveLockRequestTelemetryElement();
		convertCoauthLockToExclusiveLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertCoauthLockToExclusiveLockRequestTelemetryElement;
	}

	public static ConvertCoauthLockToExclusiveLockRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		ConvertCoauthLockToExclusiveLockRequestTelemetryElement convertCoauthLockToExclusiveLockRequestTelemetryElement = new ConvertCoauthLockToExclusiveLockRequestTelemetryElement();
		convertCoauthLockToExclusiveLockRequestTelemetryElement.ReadFromReader(reader);
		return convertCoauthLockToExclusiveLockRequestTelemetryElement;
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
