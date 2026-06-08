using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.6.0")]
internal class FixIncreaseItemUriWidth : SearchAnalyticsReportingDatabaseAction
{
	public override string Description => "Update sprocs to handle ItemUri width of 4000 characters correctly";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(38540890u, string.Format(CultureInfo.InvariantCulture, "Update sprocs to handle ItemUri width of 4000 characters in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
	}
}
