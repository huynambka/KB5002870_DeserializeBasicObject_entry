using System;
using System.Collections.Generic;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;

namespace Cobalt.SerializationElements.RequestBatchTelemetry;

public class RequestBatchTelemetryElement : SerializationElementAuto
{
	public string FileExtension { get; set; }

	public FileType.KnownId KnownFileTypeId { get; set; }

	public ulong ClientScenarioFlags { get; set; }

	public ArrayGuid SiteId { get; set; }

	public ArrayGuid DocId { get; set; }

	public CompactUserAgent UserAgent { get; set; }

	public ResourceConsumptionMetrics OverallResources { get; set; }

	public List<RequestTelemetry> Requests { get; set; }

	public ReferenceGuidHashTableMetrics ReferenceGuidHashTableMetrics { get; set; }

	public Cobalt.BuildNumber ServerBuildNumber { get; set; }

	public PerformanceTrace ExecutionPerformanceTrace { get; set; }

	public ClientMachineIdElement ClientMachineId { get; set; }

	public static RequestBatchTelemetryElement Read(Atom atom, ulong offset = 0uL)
	{
		if (atom == null)
		{
			throw new ArgumentNullException();
		}
		CobaltBinaryReader reader = new CobaltBinaryReader(atom, offset);
		RequestBatchTelemetryElement requestBatchTelemetryElement = new RequestBatchTelemetryElement();
		requestBatchTelemetryElement.ReadFromReader(new BinarySerializationReader(reader));
		return requestBatchTelemetryElement;
	}

	public static RequestBatchTelemetryElement Read(uint signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestBatchTelemetryElement requestBatchTelemetryElement = new RequestBatchTelemetryElement();
		requestBatchTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestBatchTelemetryElement;
	}

	public static RequestBatchTelemetryElement Read(ArrayGuid signature, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(signature, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestBatchTelemetryElement requestBatchTelemetryElement = new RequestBatchTelemetryElement();
		requestBatchTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestBatchTelemetryElement;
	}

	public static RequestBatchTelemetryElement Read(BinaryHeader header, Atom atom, bool nullIfSignatureError = false)
	{
		BinarySerializationReader binarySerializationReader = SerializationElement.ReadHelper(header, atom, nullIfSignatureError);
		if (binarySerializationReader == null)
		{
			return null;
		}
		RequestBatchTelemetryElement requestBatchTelemetryElement = new RequestBatchTelemetryElement();
		requestBatchTelemetryElement.ReadFromReader(binarySerializationReader);
		return requestBatchTelemetryElement;
	}

	public static RequestBatchTelemetryElement Deserialize(SerializationReader reader)
	{
		RequestBatchTelemetryElement requestBatchTelemetryElement = new RequestBatchTelemetryElement();
		requestBatchTelemetryElement.ReadFromReader(reader);
		return requestBatchTelemetryElement;
	}

	protected override void ReadItemGroup(CobaltBinaryReader reader, int itemGroupId, long positionEndOfItems)
	{
		if (itemGroupId != 0 || reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		FileExtension = StringBinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		KnownFileTypeId = (FileType.KnownId)UInt32BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition >= positionEndOfItems)
		{
			return;
		}
		ClientScenarioFlags = UInt64BinarySerializer.ReadFromBinary(reader);
		if (reader.LogicalPosition < positionEndOfItems)
		{
			SiteId = ArrayGuid.ReadFromBinary(reader);
			if (reader.LogicalPosition < positionEndOfItems)
			{
				DocId = ArrayGuid.ReadFromBinary(reader);
			}
		}
	}

	public override void BinaryWriteElementData(SerializationWriter writer, IBinarySerializationWriter binaryWriter)
	{
		binaryWriter.WriteBeginItemGroup(0, SizeItemGroup(0));
		StringBinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, FileExtension);
		UInt32BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, (uint)KnownFileTypeId);
		UInt64BinarySerializer.WriteToBinary(binaryWriter.BinaryWriter, ClientScenarioFlags);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, SiteId);
		ArrayGuid.WriteToBinary(binaryWriter.BinaryWriter, DocId);
		if (UserAgent != null)
		{
			UserAgent.Serialize(writer, 1);
		}
		if (OverallResources != null)
		{
			OverallResources.Serialize(writer, 2);
		}
		if (Requests != null)
		{
			foreach (RequestTelemetry request in Requests)
			{
				request.Serialize(writer, 5);
			}
		}
		if (ReferenceGuidHashTableMetrics != null)
		{
			ReferenceGuidHashTableMetrics.Serialize(writer, 7);
		}
		_ = ServerBuildNumber;
		ServerBuildNumber.Serialize(writer, 9);
		if (ExecutionPerformanceTrace != null)
		{
			ExecutionPerformanceTrace.Serialize(writer, 10);
		}
		if (ClientMachineId != null)
		{
			writer.Write(ClientMachineId, 6);
		}
	}

	private ulong SizeItemGroup(int itemGroupId)
	{
		checked
		{
			if (itemGroupId == 0)
			{
				ulong num = 0uL;
				num += StringBinarySerializer.GetBinarySerializedSize(FileExtension);
				num += UInt32BinarySerializer.GetBinarySerializedSize(unchecked((uint)KnownFileTypeId));
				num += UInt64BinarySerializer.GetBinarySerializedSize(ClientScenarioFlags);
				num += ArrayGuid.GetBinarySerializedSize(SiteId);
				return num + ArrayGuid.GetBinarySerializedSize(DocId);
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
				UserAgent = CompactUserAgent.Deserialize(serializationReader);
				break;
			case 2:
				OverallResources = ResourceConsumptionMetrics.Deserialize(serializationReader);
				break;
			case 5:
			{
				if (Requests == null)
				{
					Requests = new List<RequestTelemetry>();
				}
				RequestTelemetry requestTelemetry = RequestTelemetry.Deserialize(serializationReader);
				if (requestTelemetry != null)
				{
					Requests.Add(requestTelemetry);
				}
				break;
			}
			case 7:
				ReferenceGuidHashTableMetrics = ReferenceGuidHashTableMetrics.Deserialize(serializationReader);
				break;
			case 9:
				ServerBuildNumber = Cobalt.BuildNumber.Deserialize(serializationReader);
				break;
			case 10:
				ExecutionPerformanceTrace = PerformanceTrace.Deserialize(serializationReader);
				break;
			case 6:
				ClientMachineId = ClientMachineIdElement.Deserialize(serializationReader);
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
		case 5:
			return typeof(DelayLoadedSerializationElement);
		case 7:
			return typeof(DelayLoadedSerializationElement);
		case 9:
			return typeof(DelayLoadedSerializationElement);
		case 10:
			return typeof(DelayLoadedSerializationElement);
		case 6:
			return typeof(ClientMachineIdElement);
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
		if (childElementType == typeof(DelayLoadedSerializationElement))
		{
			return 5;
		}
		if (childElementType == typeof(ClientMachineIdElement))
		{
			return 6;
		}
		if (throwIfNotFound)
		{
			throw new ErrorExceptionTag(19178436u, ErrorValue.InvalidSerialization, "Unknown element type");
		}
		return -1;
	}
}
