using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class SPStorageMetricsItemCollection : List<SPStorageMetricsItem>
{
	internal SPStorageMetricsItemCollection(int capacity)
		: base(capacity)
	{
	}
}
