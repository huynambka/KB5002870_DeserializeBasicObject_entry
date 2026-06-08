using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.26.0")]
internal class UpgradeCrawlStoresAndComponentsTables : SearchAdminDatabaseAction
{
	public override string Description => "Updating schema for MSSCrawlStores and MSSCrawlComponents";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455577u, string.Format(CultureInfo.InvariantCulture, "Updating schema for MSSCrawlStores in database {0}", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpgradeMSSCrawlStoresSchema);
		((SPAction)this).Log.DebugTag(2455578u, string.Format(CultureInfo.InvariantCulture, "Updating schema for MSSCrawlComponents in database {0}", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpgradeMSSCrawlComponentsSchema);
	}
}
