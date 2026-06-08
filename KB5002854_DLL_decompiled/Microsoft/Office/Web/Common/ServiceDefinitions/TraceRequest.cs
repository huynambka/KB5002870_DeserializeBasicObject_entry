using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.ServiceDefinitions;

[DataContract]
public struct TraceRequest : IMetricsRequest
{
	[DataMember]
	public string ProcessName { get; set; }

	[DataMember]
	public int ProcessId { get; set; }

	[DataMember]
	public DateTime Time { get; set; }

	[DataMember]
	public uint Tag { get; set; }

	[DataMember]
	public LogCategory Category { get; set; }

	[DataMember]
	public Log.Level Level { get; set; }

	[DataMember]
	public string Message { get; set; }

	[DataMember]
	public RemoteCorrelationData Correlation { get; set; }

	public int Attempts { get; set; }
}
