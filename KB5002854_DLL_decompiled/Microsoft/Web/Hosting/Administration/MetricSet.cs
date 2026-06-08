using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class MetricSet
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Unit { get; set; }

	[DataMember]
	public DateTime StartTime { get; set; }

	[DataMember]
	public DateTime EndTime { get; set; }

	[DataMember]
	public TimeSpan TimeGrain { get; set; }

	[DataMember]
	public List<MetricSample> Values { get; set; }

	public MetricSet()
	{
		Values = new List<MetricSample>();
	}

	public MetricSet(string name, string units, DateTime startTime, DateTime endTime, TimeSpan timeGrain)
		: this()
	{
		Name = name;
		Unit = units;
		StartTime = startTime;
		EndTime = endTime;
		TimeGrain = timeGrain;
	}
}
