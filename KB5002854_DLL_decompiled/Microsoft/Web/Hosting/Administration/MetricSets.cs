using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract(Namespace = "http://schemas.microsoft.com/windowsazure")]
public class MetricSets : List<MetricSet>
{
	public MetricSets()
	{
	}

	public MetricSets(List<MetricSet> metricSets)
		: base((IEnumerable<MetricSet>)metricSets)
	{
	}
}
