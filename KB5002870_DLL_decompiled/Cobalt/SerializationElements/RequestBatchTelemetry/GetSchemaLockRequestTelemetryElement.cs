using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class GetSchemaLockRequestTelemetryElement : SerializationElementManual
{
	public LockId ExclusiveLockId { get; set; }

	public ArrayGuid ClientId { get; set; }

	public LockType LockType { get; set; }

	public ExclusiveLockReturnReasonType ExclusiveLockReturnReason { get; set; }

	public static GetSchemaLockRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		GetSchemaLockRequestTelemetryElement getSchemaLockRequestTelemetryElement = new GetSchemaLockRequestTelemetryElement();
		getSchemaLockRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return getSchemaLockRequestTelemetryElement;
	}

	public static GetSchemaLockRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GetSchemaLockRequestTelemetryElement getSchemaLockRequestTelemetryElement = new GetSchemaLockRequestTelemetryElement();
		getSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return getSchemaLockRequestTelemetryElement;
	}

	public static GetSchemaLockRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GetSchemaLockRequestTelemetryElement getSchemaLockRequestTelemetryElement = new GetSchemaLockRequestTelemetryElement();
		getSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return getSchemaLockRequestTelemetryElement;
	}

	public static GetSchemaLockRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		GetSchemaLockRequestTelemetryElement getSchemaLockRequestTelemetryElement = new GetSchemaLockRequestTelemetryElement();
		getSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return getSchemaLockRequestTelemetryElement;
	}

	public static GetSchemaLockRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		GetSchemaLockRequestTelemetryElement getSchemaLockRequestTelemetryElement = new GetSchemaLockRequestTelemetryElement();
		getSchemaLockRequestTelemetryElement.ReadFromReader(reader);
		return getSchemaLockRequestTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ExclusiveLockId = LockId.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ClientId = ArrayGuid.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			LockType = (LockType)UInt32BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				ExclusiveLockReturnReason = (ExclusiveLockReturnReasonType)UInt32BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		LockId.WriteToBinary(binaryWriter.BinaryWriter, ExclusiveLockId);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClientId);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)LockType);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)ExclusiveLockReturnReason);
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += LockId.GetBinarySerializedSize(ExclusiveLockId);
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)LockType));
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)ExclusiveLockReturnReason));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
