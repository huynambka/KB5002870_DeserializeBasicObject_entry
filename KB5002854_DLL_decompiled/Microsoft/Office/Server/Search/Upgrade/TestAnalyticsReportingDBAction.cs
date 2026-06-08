using System.Globalization;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.1.0")]
internal class TestAnalyticsReportingDBAction : SearchAnalyticsReportingDatabaseAction
{
	public override string Description => "Test the upgrade process for AnalyticsReportingDatabase.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2474247u, string.Format(CultureInfo.InvariantCulture, "Test the upgrade process for AnalyticsReportingDatabase. '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
	}
}
