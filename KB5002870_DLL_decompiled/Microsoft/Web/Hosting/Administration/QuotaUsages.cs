using System.Collections.Generic;
using System.Runtime.Serialization;

namespace Microsoft.Web.Hosting.Administration;

[CollectionDataContract]
public class QuotaUsages : List<QuotaUsage>
{
	public QuotaUsages()
	{
	}

	public QuotaUsages(List<QuotaUsage> quotaUsages)
		: base((IEnumerable<QuotaUsage>)quotaUsages)
	{
	}
}
