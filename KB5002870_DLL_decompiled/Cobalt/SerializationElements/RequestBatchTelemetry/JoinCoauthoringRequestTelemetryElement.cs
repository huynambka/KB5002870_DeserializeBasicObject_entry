using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class JoinCoauthoringRequestTelemetryElement : SerializationElementManual
{
	public LockId ExclusiveLockId { get; set; }

	public ArrayGuid ClientId { get; set; }

	public LockType LockType { get; set; }

	public CoauthStatusType CoauthStatus { get; set; }

	public ExclusiveLockReturnReasonType ExclusiveLockReturnReason { get; set; }

	public static JoinCoauthoringRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		JoinCoauthoringRequestTelemetryElement joinCoauthoringRequestTelemetryElement = new JoinCoauthoringRequestTelemetryElement();
		joinCoauthoringRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return joinCoauthoringRequestTelemetryElement;
	}

	public static JoinCoauthoringRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		JoinCoauthoringRequestTelemetryElement joinCoauthoringRequestTelemetryElement = new JoinCoauthoringRequestTelemetryElement();
		joinCoauthoringRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return joinCoauthoringRequestTelemetryElement;
	}

	public static JoinCoauthoringRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		JoinCoauthoringRequestTelemetryElement joinCoauthoringRequestTelemetryElement = new JoinCoauthoringRequestTelemetryElement();
		joinCoauthoringRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return joinCoauthoringRequestTelemetryElement;
	}

	public static JoinCoauthoringRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		JoinCoauthoringRequestTelemetryElement joinCoauthoringRequestTelemetryElement = new JoinCoauthoringRequestTelemetryElement();
		joinCoauthoringRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return joinCoauthoringRequestTelemetryElement;
	}

	public static JoinCoauthoringRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		JoinCoauthoringRequestTelemetryElement joinCoauthoringRequestTelemetryElement = new JoinCoauthoringRequestTelemetryElement();
		joinCoauthoringRequestTelemetryElement.ReadFromReader(reader);
		return joinCoauthoringRequestTelemetryElement;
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
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		LockType = (LockType)UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			CoauthStatus = (CoauthStatusType)UInt32BinarySerializer.ReadFromBinary(reader);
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
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)CoauthStatus);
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
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)CoauthStatus));
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)ExclusiveLockReturnReason));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
