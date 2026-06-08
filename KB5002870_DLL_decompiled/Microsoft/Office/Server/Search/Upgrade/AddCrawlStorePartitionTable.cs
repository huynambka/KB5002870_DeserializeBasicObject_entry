using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.120.0")]
internal class AddCrawlStorePartitionTable : SearchAdminDatabaseAction
{
	public override string Description => "Add crawl store partition table.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455758u, string.Format(CultureInfo.InvariantCulture, "Add crawl store partition table on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddCrawlStorePartitionTable);
	}
}
