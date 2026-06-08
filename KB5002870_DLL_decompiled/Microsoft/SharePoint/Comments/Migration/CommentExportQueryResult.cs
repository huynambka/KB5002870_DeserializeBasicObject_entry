using System.Collections.Generic;

namespace Microsoft.SharePoint.Comments.Migration;

internal class CommentExportQueryResult
{
	internal IList<CommentExportData> Comments { get; private set; }

	internal string SkipToken { get; private set; }

	internal CommentExportQueryResult(IList<CommentExportData> comments, string skipToken)
	{
		Comments = comments;
		SkipToken = skipToken;
	}
}
