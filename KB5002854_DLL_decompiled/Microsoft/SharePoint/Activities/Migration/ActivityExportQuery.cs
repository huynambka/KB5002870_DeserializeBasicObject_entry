using System;

namespace Microsoft.SharePoint.Activities.Migration;

internal class ActivityExportQuery
{
	private const int DefaultPageSize = 2000;

	internal Guid DocId { get; set; }

	internal int PageSize { get; set; }

	internal string SkipToken { get; set; }

	internal ActivityExportQuery()
	{
		PageSize = 2000;
	}
}
