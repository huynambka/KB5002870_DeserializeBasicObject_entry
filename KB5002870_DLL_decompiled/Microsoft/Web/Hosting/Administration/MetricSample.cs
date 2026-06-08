using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class MetricSample
{
	[DataMember]
	public DateTime TimeCreated { get; set; }

	[DataMember]
	public long? Total { get; set; }

	[DataMember]
	public long? Minimum { get; set; }

	[DataMember]
	public long? Maximum { get; set; }

	[DataMember]
	public long? Count { get; set; }

	public MetricSample()
	{
	}

	public MetricSample(long total, DateTime timeCreated)
	{
		Total = total;
		TimeCreated = timeCreated;
		Count = 1L;
	}
}
