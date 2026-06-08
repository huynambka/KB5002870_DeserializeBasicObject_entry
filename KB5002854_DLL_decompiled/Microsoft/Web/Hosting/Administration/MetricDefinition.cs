using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[DataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class MetricDefinition
{
	[DataMember]
	public string Name { get; set; }

	[DataMember]
	public string Unit { get; set; }

	[DataMember]
	public List<MetricAvailabilily> MetricAvailabilities { get; set; }

	public MetricDefinition()
	{
		MetricAvailabilities = new List<MetricAvailabilily>();
	}

	public MetricDefinition(string name, string unit)
		: this()
	{
		Name = name;
		Unit = unit;
	}
}
