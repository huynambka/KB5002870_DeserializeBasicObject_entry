using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.ServiceDefinitions;

[DataContract]
public struct PerfCounterRequest : IMetricsRequest
{
	[DataMember]
	public string ProcessName { get; set; }

	[DataMember]
	public int ProcessId { get; set; }

	[DataMember]
	public DateTime Time { get; set; }

	[DataMember]
	public PerfCounterId Counter { get; set; }

	[DataMember]
	public PerfCounterRequestAction Action { get; set; }

	[DataMember]
	public long Value { get; set; }

	[DataMember]
	public RemoteCorrelationData Correlation { get; set; }

	public int Attempts { get; set; }
}
