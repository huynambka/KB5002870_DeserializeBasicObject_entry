using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class PartitionMoveOrderComparer : IComparer<CrawlDatabasePartitionInfo>
{
	public int Compare(CrawlDatabasePartitionInfo x, CrawlDatabasePartitionInfo y)
	{
		if (x.Parent.ID == y.Parent.ID)
		{
			return y.DocumentCount - x.DocumentCount;
		}
		if (x.Parent.DocumentCount == y.Parent.DocumentCount)
		{
			return y.DocumentCount - x.DocumentCount;
		}
		return y.Parent.DocumentCount - x.Parent.DocumentCount;
	}
}
