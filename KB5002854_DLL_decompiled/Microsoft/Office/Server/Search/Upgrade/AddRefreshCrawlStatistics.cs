using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.34.0")]
internal class AddRefreshCrawlStatistics : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade Crawl Statistics table for Office 15";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455617u, string.Format(CultureInfo.InvariantCulture, "Executing upgrade script UpgradeMssCrawlStatistics on database {0}", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpgradeMssCrawlStatistics);
		((SPAction)this).Log.DebugTag(2455618u, "Finished executing upgrade script UpgradeMssCrawlStatistics.");
	}
}
