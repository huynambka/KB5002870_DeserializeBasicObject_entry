using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class RefreshCoauthoringSessionRequestTelemetryElement : SerializationElementManual
{
	public ArrayGuid ClientId { get; set; }

	public LockType LockType { get; set; }

	public CoauthStatusType CoauthStatus { get; set; }

	public ExclusiveLockReturnReasonType ExclusiveLockReturnReason { get; set; }

	public static RefreshCoauthoringSessionRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RefreshCoauthoringSessionRequestTelemetryElement refreshCoauthoringSessionRequestTelemetryElement = new RefreshCoauthoringSessionRequestTelemetryElement();
		refreshCoauthoringSessionRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return refreshCoauthoringSessionRequestTelemetryElement;
	}

	public static RefreshCoauthoringSessionRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RefreshCoauthoringSessionRequestTelemetryElement refreshCoauthoringSessionRequestTelemetryElement = new RefreshCoauthoringSessionRequestTelemetryElement();
		refreshCoauthoringSessionRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return refreshCoauthoringSessionRequestTelemetryElement;
	}

	public static RefreshCoauthoringSessionRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RefreshCoauthoringSessionRequestTelemetryElement refreshCoauthoringSessionRequestTelemetryElement = new RefreshCoauthoringSessionRequestTelemetryElement();
		refreshCoauthoringSessionRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return refreshCoauthoringSessionRequestTelemetryElement;
	}

	public static RefreshCoauthoringSessionRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RefreshCoauthoringSessionRequestTelemetryElement refreshCoauthoringSessionRequestTelemetryElement = new RefreshCoauthoringSessionRequestTelemetryElement();
		refreshCoauthoringSessionRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return refreshCoauthoringSessionRequestTelemetryElement;
	}

	public static RefreshCoauthoringSessionRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		RefreshCoauthoringSessionRequestTelemetryElement refreshCoauthoringSessionRequestTelemetryElement = new RefreshCoauthoringSessionRequestTelemetryElement();
		refreshCoauthoringSessionRequestTelemetryElement.ReadFromReader(reader);
		return refreshCoauthoringSessionRequestTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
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
				num += ArrayGuid.GetBinarySerializedSize(ClientId);
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)LockType));
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)CoauthStatus));
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)ExclusiveLockReturnReason));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
