using System.Collections.Generic;

namespace Microsoft.SharePoint.Comments;

internal class CommentQueryResult
{
	internal List<SPComment> Comments;

	internal string PageInfo;

	internal bool HasNextLink;

	internal int Limit;

	internal long TotalCount;

	internal CommentQueryResult()
	{
		Comments = new List<SPComment>();
		PageInfo = "";
		HasNextLink = false;
		Limit = 0;
		TotalCount = 0L;
	}
}
