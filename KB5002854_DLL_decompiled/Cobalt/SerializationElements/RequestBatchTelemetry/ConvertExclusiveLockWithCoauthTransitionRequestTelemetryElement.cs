using System;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement : SerializationElementManual
{
	public LockId ExclusiveLockId { get; set; }

	public ArrayGuid ClientId { get; set; }

	public CoauthStatusType CoauthStatus { get; set; }

	public static ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement convertExclusiveLockWithCoauthTransitionRequestTelemetryElement = new ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement();
		convertExclusiveLockWithCoauthTransitionRequestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return convertExclusiveLockWithCoauthTransitionRequestTelemetryElement;
	}

	public static ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement convertExclusiveLockWithCoauthTransitionRequestTelemetryElement = new ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement();
		convertExclusiveLockWithCoauthTransitionRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertExclusiveLockWithCoauthTransitionRequestTelemetryElement;
	}

	public static ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement convertExclusiveLockWithCoauthTransitionRequestTelemetryElement = new ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement();
		convertExclusiveLockWithCoauthTransitionRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertExclusiveLockWithCoauthTransitionRequestTelemetryElement;
	}

	public static ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement convertExclusiveLockWithCoauthTransitionRequestTelemetryElement = new ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement();
		convertExclusiveLockWithCoauthTransitionRequestTelemetryElement.ReadFromReader(binarySerializationReader);
		return convertExclusiveLockWithCoauthTransitionRequestTelemetryElement;
	}

	public static ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement Deserialize(SerializationReader reader)
	{
		ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement convertExclusiveLockWithCoauthTransitionRequestTelemetryElement = new ConvertExclusiveLockWithCoauthTransitionRequestTelemetryElement();
		convertExclusiveLockWithCoauthTransitionRequestTelemetryElement.ReadFromReader(reader);
		return convertExclusiveLockWithCoauthTransitionRequestTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ExclusiveLockId = LockId.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			ClientId = ArrayGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				CoauthStatus = (CoauthStatusType)UInt32BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		LockId.WriteToBinary(binaryWriter.BinaryWriter, ExclusiveLockId);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, ClientId);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)CoauthStatus);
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
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)CoauthStatus));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}
}
