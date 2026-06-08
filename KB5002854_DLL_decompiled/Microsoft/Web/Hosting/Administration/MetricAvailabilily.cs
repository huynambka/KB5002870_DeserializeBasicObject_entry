using System;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class MetricAvailabilily
{
	[DataMember]
	public TimeSpan TimeGrain { get; set; }

	[DataMember]
	public TimeSpan Retention { get; set; }

	public MetricAvailabilily()
	{
	}

	public MetricAvailabilily(TimeSpan timeGrain, TimeSpan retention)
	{
		TimeGrain = timeGrain;
		Retention = retention;
	}
}
