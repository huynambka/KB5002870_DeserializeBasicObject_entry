using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Office.Server.Utilities;

internal class QueryClauseCollectionComparer : IComparer<QueryClauseCollection>, IComparer<QueryClause>
{
	public int Compare(QueryClauseCollection x, QueryClauseCollection y)
	{
		if (x == null && y == null)
		{
			return 0;
		}
		if (x == null)
		{
			return -1;
		}
		if (y == null)
		{
			return 1;
		}
		checked
		{
			if (x.Count != y.Count)
			{
				return x.Count - y.Count;
			}
			for (int i = 0; i < x.Count; i++)
			{
				int num = Compare(x[i], y[i]);
				if (num != 0)
				{
					return num;
				}
			}
			return 0;
		}
	}

	public int Compare(QueryClause x, QueryClause y)
	{
		if (x == null && y == null)
		{
			return 0;
		}
		if (x == null)
		{
			return -1;
		}
		if (y == null)
		{
			return 1;
		}
		return string.Compare(x.ClauseXml, y.ClauseXml, ignoreCase: false, CultureInfo.CurrentUICulture);
	}
}
