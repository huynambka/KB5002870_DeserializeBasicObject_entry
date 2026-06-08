using System;
using System.Collections.Generic;
using System.Linq;
using Cobalt.AllMetrics;
using Cobalt.Base;
using Cobalt.Base.IO;
using Cobalt.PerformanceTracing;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;

namespace Cobalt;

[AutoRandomUsingConstructor]
public class RequestBatchTelemetry : ICobaltSerializable, IDiagnosticDumpable, ICloneable
{
	public ArrayGuid DocId { get; set; }

	public ArrayGuid SiteId { get; set; }

	public FileType FileType { get; private set; }

	public uint ClientScenarioFlags { get; private set; }

	public CompactUserAgent UserAgent { get; private set; }

	public BuildNumber? ServerBuildNumber { get; private set; }

	public PerformanceTrace PerformanceTrace { get; private set; }

	public ReferenceGuidHashTableMetrics ReferenceGuidHashTableMetrics { get; private set; }

	public ArrayGuid ClientMachineGuid { get; private set; }

	public List<RequestTelemetry> Requests { get; private set; }

	public FormattedString DiagnosticDumpName => "RequestBatchTelemetry";

	[AutoRandomConstructor]
	public RequestBatchTelemetry(RequestBatch requestBatch, BuildNumber? serverBuildNumber = null, PerformanceTrace performanceTrace = null, bool excludeDetailedRequestInfo = false)
	{
		if (!string.IsNullOrEmpty(requestBatch.GenericRequestBatchOption.Input.DocUrl))
		{
			FileType = FileType.GetFromUri(requestBatch.GenericRequestBatchOption.Input.DocUrl, unknownIfInvalidUri: false);
		}
		else
		{
			FileType = FileType.UnknownFileType;
		}
		ClientScenarioFlags = requestBatch.CoreRequestBatchOption.Input.RoundtripClientScenario.GetUInt32Value();
		UserAgent = new CompactUserAgent(requestBatch.CoreRequestBatchOption.Input.UserAgent);
		if (serverBuildNumber.HasValue)
		{
			ServerBuildNumber = serverBuildNumber.Value;
		}
		ReferenceGuidHashTableMetrics = requestBatch.GetMetrics<ReferenceGuidHashTableMetrics>();
		Requests = (from x in requestBatch.Requests
			where !(x is NoOpRequest)
			select new RequestTelemetry(x, excludeDetailedRequestInfo)).ToList();
		if (performanceTrace != null)
		{
			PerformanceTrace = performanceTrace;
		}
		else
		{
			DiagnosticRequestBatchOption diagnosticRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<DiagnosticRequestBatchOption>();
			if (diagnosticRequestBatchOption.Output.TelemetryInfo != null)
			{
				PerformanceTrace = diagnosticRequestBatchOption.Output.TelemetryInfo.PerformanceTrace;
			}
		}
		GenericPropertiesRequestBatchOption genericPropertiesRequestBatchOption = requestBatch.RequestBatchOptions.OptionOrNull<GenericPropertiesRequestBatchOption>();
		if (genericPropertiesRequestBatchOption != null && genericPropertiesRequestBatchOption.Input.Properties.TryGetValue("ClientMachineId", out var value))
		{
			try
			{
				ClientMachineGuid = value.ValueAs<GuidPropertyValue>().Value;
			}
			catch (ErrorException)
			{
			}
		}
	}

	public RequestBatchTelemetry(RequestBatch requestBatch, ArrayGuid siteId, ArrayGuid docId, BuildNumber? serverBuildNumber = null, PerformanceTrace performanceTrace = null, bool excludeDetailedRequestInfo = false)
		: this(requestBatch, serverBuildNumber, performanceTrace, excludeDetailedRequestInfo)
	{
		SiteId = siteId;
		DocId = docId;
	}

	public void SetPerformanceTrace(PerformanceTrace performanceTrace)
	{
		if (PerformanceTrace != null)
		{
			throw new InvalidOperationException("A performance trace is already present");
		}
		PerformanceTrace = performanceTrace;
	}

	public byte[] SerializeToArray()
	{
		BinarySerializationWriter binarySerializationWriter = new BinarySerializationWriter();
		Serialize(binarySerializationWriter, 1);
		Atom atom = binarySerializationWriter.FinishAndGetAtom();
		CobaltBinaryReader cobaltBinaryReader = new CobaltBinaryReader(atom);
		return cobaltBinaryReader.ReadBytes(checked((int)atom.Length));
	}

	public void SetServerBuildNumber(BuildNumber buildNumber)
	{
		if (ServerBuildNumber.HasValue)
		{
			throw new InvalidOperationException("Server build number is already set");
		}
		ServerBuildNumber = buildNumber;
	}

	public static RequestBatchTelemetry Deserialize(SerializationReader reader)
	{
		RequestBatchTelemetryElement element = RequestBatchTelemetryElement.Deserialize(reader);
		return new RequestBatchTelemetry(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		RequestBatchTelemetryElement requestBatchTelemetryElement = new RequestBatchTelemetryElement();
		requestBatchTelemetryElement.SiteId = SiteId;
		requestBatchTelemetryElement.DocId = DocId;
		requestBatchTelemetryElement.ClientScenarioFlags = ClientScenarioFlags;
		requestBatchTelemetryElement.UserAgent = UserAgent;
		requestBatchTelemetryElement.Requests = Requests;
		requestBatchTelemetryElement.ReferenceGuidHashTableMetrics = ReferenceGuidHashTableMetrics;
		requestBatchTelemetryElement.ClientMachineId = ((ClientMachineGuid != ArrayGuid.Empty) ? new ClientMachineIdElement
		{
			ClientMachineId = ClientMachineGuid
		} : null);
		requestBatchTelemetryElement.ExecutionPerformanceTrace = PerformanceTrace;
		RequestBatchTelemetryElement requestBatchTelemetryElement2 = requestBatchTelemetryElement;
		if (ServerBuildNumber.HasValue)
		{
			requestBatchTelemetryElement2.ServerBuildNumber = ServerBuildNumber.Value;
		}
		if (FileType.Id != FileType.KnownId.Unknown)
		{
			requestBatchTelemetryElement2.KnownFileTypeId = FileType.Id;
		}
		else
		{
			requestBatchTelemetryElement2.FileExtension = FileType.Extension;
		}
		writer.Write(requestBatchTelemetryElement2, idOfRootElement);
	}

	private RequestBatchTelemetry(RequestBatchTelemetryElement element)
	{
		SiteId = element.SiteId;
		DocId = element.DocId;
		FileType = ((!string.IsNullOrEmpty(element.FileExtension)) ? FileType.Get(element.FileExtension) : FileType.Get(element.KnownFileTypeId));
		ClientScenarioFlags = checked((uint)element.ClientScenarioFlags);
		UserAgent = element.UserAgent;
		ServerBuildNumber = ((element.ServerBuildNumber != default(BuildNumber)) ? new BuildNumber?(element.ServerBuildNumber) : ((BuildNumber?)null));
		Requests = element.Requests;
		ReferenceGuidHashTableMetrics = element.ReferenceGuidHashTableMetrics;
		ClientMachineGuid = ((element.ClientMachineId != null) ? element.ClientMachineId.ClientMachineId : ArrayGuid.Empty);
		PerformanceTrace = element.ExecutionPerformanceTrace;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("UserAgent", UserAgent);
		diagnosticDumpTable.AddRow("ServerBuildNumber", ServerBuildNumber);
		diagnosticDumpTable.AddRow("ClientFlags", ClientScenarioFlags);
		diagnosticDumpTable.AddRow("ClientMachineGuid", ClientMachineGuid);
		diagnosticDumpTable.AddRow("SiteId", SiteId);
		diagnosticDumpTable.AddRow("DocId", DocId);
		diagnosticDumpTable.AddRow("FileType", FileType);
		diagnosticDumpTable.AddRow("ReferenceGuidHashTableMetrics", ReferenceGuidHashTableMetrics);
		diagnosticDumpTable.AddRow("Performance Trace", PerformanceTrace);
		diagnosticDumpTable.AddRow("Requests", Requests);
		return diagnosticDumpTable;
	}

	public object Clone()
	{
		return CobaltSerializable.RoundtripObject(this);
	}
}
