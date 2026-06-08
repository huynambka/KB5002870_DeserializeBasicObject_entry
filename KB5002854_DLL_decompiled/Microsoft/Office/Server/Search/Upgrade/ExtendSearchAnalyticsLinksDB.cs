using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.6.0")]
internal class ExtendSearchAnalyticsLinksDB : SearchLinksDatabaseAction
{
	public override string Description => "Extends MSSSearchAnalytics table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466465u, string.Format(CultureInfo.InvariantCulture, "Extend MSSSearchAnalytics table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.ExtendSearchAnalyticsLinksDB);
	}
}
