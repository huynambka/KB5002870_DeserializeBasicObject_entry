using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class MetricDefinitions : List<MetricDefinition>
{
	public MetricDefinitions()
	{
	}

	public MetricDefinitions(List<MetricDefinition> metricDefinitions)
		: base((IEnumerable<MetricDefinition>)metricDefinitions)
	{
	}
}
