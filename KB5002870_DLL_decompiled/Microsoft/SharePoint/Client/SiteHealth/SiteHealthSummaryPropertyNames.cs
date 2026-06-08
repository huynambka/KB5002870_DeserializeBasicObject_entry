using System.ComponentModel;

namespace Microsoft.SharePoint.Client.SiteHealth;

[EditorBrowsable(EditorBrowsableState.Never)]
public static class SiteHealthSummaryPropertyNames
{
	public const string FailedErrorCount = "FailedErrorCount";

	public const string FailedWarningCount = "FailedWarningCount";

	public const string PassedCount = "PassedCount";

	public const string Results = "Results";
}
