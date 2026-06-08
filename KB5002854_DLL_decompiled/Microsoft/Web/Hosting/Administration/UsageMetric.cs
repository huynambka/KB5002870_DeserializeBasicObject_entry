using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract]
public class UsageMetric
{
	[DataMember]
	public DateTime Timestamp { get; set; }

	[DataMember]
	public long Requests { get; set; }

	[DataMember]
	public long OutboundBandwidth { get; set; }

	[DataMember]
	public long InboundBandwidth { get; set; }

	[DataMember]
	public long CpuTime { get; set; }
}
