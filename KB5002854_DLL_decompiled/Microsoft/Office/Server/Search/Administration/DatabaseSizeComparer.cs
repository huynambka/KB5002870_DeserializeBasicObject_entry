using System.Collections.Generic;

namespace Microsoft.Office.Server.Search.Administration;

internal sealed class DatabaseSizeComparer : IComparer<CrawlDatabaseInfo>
{
	public enum SortOrder
	{
		Ascending,
		Descending
	}

	private SortOrder sortOrder;

	public DatabaseSizeComparer(SortOrder sortOrder)
	{
		this.sortOrder = sortOrder;
	}

	public int Compare(CrawlDatabaseInfo x, CrawlDatabaseInfo y)
	{
		if (sortOrder == SortOrder.Ascending)
		{
			return x.DocumentCount - y.DocumentCount;
		}
		return y.DocumentCount - x.DocumentCount;
	}
}
