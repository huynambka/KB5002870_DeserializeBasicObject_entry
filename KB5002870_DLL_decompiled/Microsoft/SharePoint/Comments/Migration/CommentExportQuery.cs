using System;

namespace Microsoft.SharePoint.Comments.Migration;

internal class CommentExportQuery
{
	private const int DefaultPageSize = 2000;

	internal Guid DocId { get; set; }

	internal int PageSize { get; set; }

	internal string SkipToken { get; set; }

	internal CommentExportQuery()
	{
		PageSize = 2000;
	}
}
