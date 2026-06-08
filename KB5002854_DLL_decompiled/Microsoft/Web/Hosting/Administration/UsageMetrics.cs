using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract]
public class UsageMetrics : List<UsageMetric>
{
	public UsageMetrics()
	{
	}

	public UsageMetrics(List<UsageMetric> usageMetrics)
		: base((IEnumerable<UsageMetric>)usageMetrics)
	{
	}
}
