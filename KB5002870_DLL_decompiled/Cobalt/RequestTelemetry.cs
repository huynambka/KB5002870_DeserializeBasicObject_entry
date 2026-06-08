using System;
using Cobalt.AllMetrics;
using Cobalt.Serialization;
using Cobalt.SerializationElements.RequestBatchTelemetry;

namespace Cobalt;

public class RequestTelemetry : ICobaltSerializable, IDiagnosticDumpable
{
	public Type RequestType { get; private set; }

	public FilePartitionId Partition { get; private set; }

	public Error Error { get; private set; }

	public ResourceConsumptionMetrics Resources { get; private set; }

	public RequestSpecificTelemetry RequestSpecific { get; private set; }

	public FormattedString DiagnosticDumpName => "RequestTelemetry";

	public RequestTelemetry(Request request, bool excludeDetailedRequestInfo)
	{
		request.EnsureInputObject();
		RequestType = request.GetType();
		Partition = request.PartitionId;
		Error = (request.Completed ? request.Error : new Error(ErrorValue.RequestFailedForUnknownReason));
		Resources = request.GetMetrics<ResourceConsumptionMetrics>();
		RequestSpecific = ((!excludeDetailedRequestInfo) ? request.GetRequestSpecificTelemetry() : null);
	}

	public static RequestTelemetry Deserialize(SerializationReader reader)
	{
		RequestTelemetryElement element = RequestTelemetryElement.Deserialize(reader);
		return new RequestTelemetry(element);
	}

	public void Serialize(SerializationWriter writer, int idOfRootElement, int scope = 0)
	{
		writer.Write(new RequestTelemetryElement
		{
			RequestType = ProtocolRequestTypeFactory.GetTypeId(RequestType),
			Partition = Partition.AsKnown,
			Error = Error,
			Resources = Resources,
			RequestSpecific = RequestSpecific
		}, idOfRootElement);
	}

	private RequestTelemetry(RequestTelemetryElement element)
	{
		RequestType = ProtocolRequestTypeFactory.EnumToType(element.RequestType);
		Partition = new FilePartitionId(element.Partition);
		Error = element.Error;
		Resources = element.Resources;
		RequestSpecific = element.RequestSpecific;
	}

	public object ToDiagnosticDump()
	{
		DiagnosticDumpTable diagnosticDumpTable = new DiagnosticDumpTable();
		diagnosticDumpTable.AddRow("RequestType", RequestType.Name);
		diagnosticDumpTable.AddRow("Partition", Partition.ToDiagnosticString());
		diagnosticDumpTable.AddRow("Success?", Error == null);
		diagnosticDumpTable.AddRow("Error", Error);
		diagnosticDumpTable.AddRow("Resources", Resources);
		diagnosticDumpTable.AddRow("RequestSpecific", RequestSpecific);
		return diagnosticDumpTable;
	}
}
