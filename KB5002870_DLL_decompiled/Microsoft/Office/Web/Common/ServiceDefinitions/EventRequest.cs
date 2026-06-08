using System;
using System.Runtime.Serialization;

namespace Microsoft.Office.Web.Common.ServiceDefinitions;

[DataContract]
public struct EventRequest : IMetricsRequest
{
	[DataMember]
	public string[] Arguments;

	[DataMember]
	public string ProcessName { get; set; }

	[DataMember]
	public int ProcessId { get; set; }

	[DataMember]
	public DateTime Time { get; set; }

	[DataMember]
	public uint Tag { get; set; }

	[DataMember]
	public EventId Event { get; set; }

	[DataMember]
	public RemoteCorrelationData Correlation { get; set; }

	public int Attempts { get; set; }
}
