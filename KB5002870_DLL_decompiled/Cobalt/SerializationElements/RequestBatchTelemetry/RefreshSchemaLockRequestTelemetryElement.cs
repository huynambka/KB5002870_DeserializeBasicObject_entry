using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class RefreshSchemaLockRequestTelemetryElement : SerializationElementManual
{
	public ArrayGuid ClientId { get; set; }

	public LockType LockType { get; set; }

	public ExclusiveLockReturnReasonType ExclusiveLockReturnReason { get; set; }

	public static RefreshSchemaLockRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RefreshSchemaLockRequestTelemetryElement refreshSchemaLockRequestTelemetryElement = new RefreshSchemaLockRequestTelemetryElement();
		refreshSchemaLockRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return refreshSchemaLockRequestTelemetryElement;
	}

	public static RefreshSchemaLockRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RefreshSchemaLockRequestTelemetryElement refreshSchemaLockRequestTelemetryElement = new RefreshSchemaLockRequestTelemetryElement();
		refreshSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return refreshSchemaLockRequestTelemetryElement;
	}

	public static RefreshSchemaLockRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RefreshSchemaLockRequestTelemetryElement refreshSchemaLockRequestTelemetryElement = new RefreshSchemaLockRequestTelemetryElement();
		refreshSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return refreshSchemaLockRequestTelemetryElement;
	}

	public static RefreshSchemaLockRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RefreshSchemaLockRequestTelemetryElement refreshSchemaLockRequestTelemetryElement = new RefreshSchemaLockRequestTelemetryElement();
		refreshSchemaLockRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return refreshSchemaLockRequestTelemetryElement;
	}

	public static RefreshSchemaLockRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		RefreshSchemaLockRequestTelemetryElement refreshSchemaLockRequestTelemetryElement = new RefreshSchemaLockRequestTelemetryElement();
		refreshSchemaLockRequestTelemetryElement.ReadFromReader(reader);
		return refreshSchemaLockRequestTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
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
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)LockType));
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)ExclusiveLockReturnReason));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
