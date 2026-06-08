using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Likes;

internal class LikedByQuery
{
	internal string SkipToken { get; set; }

	internal int? RowLimit { get; set; }

	internal SPUser User { get; set; }

	internal LikedByQuery()
	{
		RowLimit = null;
		SkipToken = null;
		User = null;
	}

	internal LikedByQuery(RESTfulQuery query)
	{
		RowLimit = null;
		SkipToken = null;
		User = null;
		if (query != null && query.QueryableExpression != null)
		{
			if (!string.IsNullOrEmpty(query.QueryableExpression.SkipToken))
			{
				SkipToken = Uri.UnescapeDataString(query.QueryableExpression.SkipToken);
			}
			RowLimit = query.QueryableExpression.Take;
		}
	}
}
