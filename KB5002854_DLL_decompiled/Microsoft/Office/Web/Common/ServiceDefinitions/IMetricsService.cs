using System.Collections.Generic;
using System.ServiceModel;

namespace Microsoft.Office.Web.Common.ServiceDefinitions;

[ServiceContract]
public interface IMetricsService
{
	[OperationContract(IsOneWay = true)]
	void TraceTags(List<TraceRequest> traceStatements);

	[OperationContract(IsOneWay = true)]
	void WriteEvents(List<EventRequest> events);

	[OperationContract(IsOneWay = true)]
	void ModifyPerfCounters(List<PerfCounterRequest> perfCounterChanges);

	[OperationContract]
	Log.Level GetTraceLevel(LogCategory category);
}
