using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.113.0")]
internal class UpgradeCategoryName : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade CategoryName of CrawledProperties to localized value.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455751u, string.Format(CultureInfo.InvariantCulture, "Upgrade CategoryName of CrawledProperties to localized value in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpgradeCategoryNameCrawledProperties);
	}
}
