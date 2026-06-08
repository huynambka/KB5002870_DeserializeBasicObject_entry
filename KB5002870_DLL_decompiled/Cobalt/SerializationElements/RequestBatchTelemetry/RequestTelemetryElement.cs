using System;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class RequestTelemetryElement : SerializationElementAuto
{
	public ProtocolRequestType RequestType { get; set; }

	public FilePartitionId.Known Partition { get; set; }

	public Cobalt.Error Error { get; set; }

	public ResourceConsumptionMetrics Resources { get; set; }

	public RequestSpecificTelemetry RequestSpecific { get; set; }

	public static RequestTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RequestTelemetryElement requestTelemetryElement = new RequestTelemetryElement();
		requestTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return requestTelemetryElement;
	}

	public static RequestTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestTelemetryElement requestTelemetryElement = new RequestTelemetryElement();
		requestTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestTelemetryElement;
	}

	public static RequestTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestTelemetryElement requestTelemetryElement = new RequestTelemetryElement();
		requestTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestTelemetryElement;
	}

	public static RequestTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestTelemetryElement requestTelemetryElement = new RequestTelemetryElement();
		requestTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestTelemetryElement;
	}

	public static RequestTelemetryElement Deserialize(SerializationReader reader)
	{
		RequestTelemetryElement requestTelemetryElement = new RequestTelemetryElement();
		requestTelemetryElement.ReadFromReader(reader);
		return requestTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId == 0 && reader.LogicalPosition < positionEndOfItems)
		{
			RequestType = (ProtocolRequestType)UInt32BinarySerializer.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				Partition = (FilePartitionId.Known)UInt32BinarySerializer.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)RequestType);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)Partition);
		if (Error != null)
		{
			Error.Serialize(writer, 1);
		}
		if (Resources != null)
		{
			Resources.Serialize(writer, 2);
		}
		if (RequestSpecific != null)
		{
			if (RequestSpecific is QueryChangesRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 10, 20);
			}
			else if (RequestSpecific is PutChangesRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 11, 20);
			}
			else if (RequestSpecific is ConvertCoauthLockToExclusiveLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 12, 20);
			}
			else if (RequestSpecific is JoinCoauthoringRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 13, 20);
			}
			else if (RequestSpecific is ExitCoauthoringRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 14, 20);
			}
			else if (RequestSpecific is GetCoauthoringStatusRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 15, 20);
			}
			else if (RequestSpecific is RefreshCoauthoringSessionRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 16, 20);
			}
			else if (RequestSpecific is MarkCoauthTransitionCompleteRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 17, 20);
			}
			else if (RequestSpecific is GetSchemaLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 18, 20);
			}
			else if (RequestSpecific is RefreshSchemaLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 19, 20);
			}
			else if (RequestSpecific is ReleaseSchemaLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 20, 20);
			}
			else if (RequestSpecific is ConvertSchemaLockToExclusiveLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 21, 20);
			}
			else if (RequestSpecific is CheckExclusiveLockAvailabilityRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 22, 20);
			}
			else if (RequestSpecific is GetExclusiveLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 23, 20);
			}
			else if (RequestSpecific is RefreshExclusiveLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 24, 20);
			}
			else if (RequestSpecific is ReleaseExclusiveLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 25, 20);
			}
			else if (RequestSpecific is ConvertExclusiveLockWithCoauthTransitionRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 26, 20);
			}
			else if (RequestSpecific is ConvertExclusiveLockToSchemaLockRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 27, 20);
			}
			else if (RequestSpecific is AbortStreamUpdateRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 28, 20);
			}
			else if (RequestSpecific is CommitStreamUpdateRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 29, 20);
			}
			else if (RequestSpecific is CreateStreamUpdateSessionRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 30, 20);
			}
			else if (RequestSpecific is StreamFragmentUpdateRequest.Telemetry)
			{
				RequestSpecific.Serialize(writer, 31, 20);
			}
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)RequestType));
				return num + UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)Partition));
			}
			throw new ErrorExceptionTag(19178435u, ErrorValue.InvalidSerialization);
		}
	}

	protected override void ReadManagedChildElements(SerializationReader reader)
	{
		SerializationReader serializationReader;
		while ((serializationReader = reader.ReadNextChild()) != null)
		{
			switch (serializationReader.ElementId)
			{
			case 1:
				Error = Cobalt.Error.Deserialize(serializationReader);
				break;
			case 2:
				Resources = ResourceConsumptionMetrics.Deserialize(serializationReader);
				break;
			case 10:
				RequestSpecific = QueryChangesRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 11:
				RequestSpecific = PutChangesRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 12:
				RequestSpecific = ConvertCoauthLockToExclusiveLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 13:
				RequestSpecific = JoinCoauthoringRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 14:
				RequestSpecific = ExitCoauthoringRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 15:
				RequestSpecific = GetCoauthoringStatusRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 16:
				RequestSpecific = RefreshCoauthoringSessionRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 17:
				RequestSpecific = MarkCoauthTransitionCompleteRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 18:
				RequestSpecific = GetSchemaLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 19:
				RequestSpecific = RefreshSchemaLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 20:
				RequestSpecific = ReleaseSchemaLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 21:
				RequestSpecific = ConvertSchemaLockToExclusiveLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 22:
				RequestSpecific = CheckExclusiveLockAvailabilityRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 23:
				RequestSpecific = GetExclusiveLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 24:
				RequestSpecific = RefreshExclusiveLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 25:
				RequestSpecific = ReleaseExclusiveLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 26:
				RequestSpecific = ConvertExclusiveLockWithCoauthTransitionRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 27:
				RequestSpecific = ConvertExclusiveLockToSchemaLockRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 28:
				RequestSpecific = AbortStreamUpdateRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 29:
				RequestSpecific = CommitStreamUpdateRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 30:
				RequestSpecific = CreateStreamUpdateSessionRequest.Telemetry.Deserialize(serializationReader);
				break;
			case 31:
				RequestSpecific = StreamFragmentUpdateRequest.Telemetry.Deserialize(serializationReader);
				break;
			}
		}
	}

	public override Type GetElementType(int childElementId, bool throwIfNotFound)
	{
		switch (childElementId)
		{
		case 1:
			return typeof(DelayLoadedSerializationElement);
		case 2:
			return typeof(DelayLoadedSerializationElement);
		case 10:
			return typeof(DelayLoadedSerializationElement);
		case 11:
			return typeof(DelayLoadedSerializationElement);
		case 12:
			return typeof(DelayLoadedSerializationElement);
		case 13:
			return typeof(DelayLoadedSerializationElement);
		case 14:
			return typeof(DelayLoadedSerializationElement);
		case 15:
			return typeof(DelayLoadedSerializationElement);
		case 16:
			return typeof(DelayLoadedSerializationElement);
		case 17:
			return typeof(DelayLoadedSerializationElement);
		case 18:
			return typeof(DelayLoadedSerializationElement);
		case 19:
			return typeof(DelayLoadedSerializationElement);
		case 20:
			return typeof(DelayLoadedSerializationElement);
		case 21:
			return typeof(DelayLoadedSerializationElement);
		case 22:
			return typeof(DelayLoadedSerializationElement);
		case 23:
			return typeof(DelayLoadedSerializationElement);
		case 24:
			return typeof(DelayLoadedSerializationElement);
		case 25:
			return typeof(DelayLoadedSerializationElement);
		case 26:
			return typeof(DelayLoadedSerializationElement);
		case 27:
			return typeof(DelayLoadedSerializationElement);
		case 28:
			return typeof(DelayLoadedSerializationElement);
		case 29:
			return typeof(DelayLoadedSerializationElement);
		case 30:
			return typeof(DelayLoadedSerializationElement);
		case 31:
			return typeof(DelayLoadedSerializationElement);
		default:
			if (throwIfNotFound)
			{
				throw new ErrorExceptionTag(20764741u, ErrorValue.InvalidSerialization, "Unknown element type");
			}
			return null;
		}
	}

	public override int GetElementId(Type childElementType, bool throwIfNotFound)
	{
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
