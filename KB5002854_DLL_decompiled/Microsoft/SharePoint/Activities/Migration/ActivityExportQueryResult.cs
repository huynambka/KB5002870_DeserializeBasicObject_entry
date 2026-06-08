using System.Collections.Generic;

namespace Microsoft.SharePoint.Activities.Migration;

internal class ActivityExportQueryResult
{
	internal IList<ActivityExportImportData> Activities { get; private set; }

	internal string SkipToken { get; private set; }

	internal ActivityExportQueryResult(IList<ActivityExportImportData> activities, string skipToken)
	{
		Activities = activities;
		SkipToken = skipToken;
	}
}
