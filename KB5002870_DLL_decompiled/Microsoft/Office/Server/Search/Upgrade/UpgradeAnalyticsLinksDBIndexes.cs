using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.7.0")]
internal class UpgradeAnalyticsLinksDBIndexes : SearchLinksDatabaseAction
{
	public override string Description => "Upgrades the indexes of the MSSSearchAnalytics table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466466u, string.Format(CultureInfo.InvariantCulture, "Upgrade indexes for MSSSearchAnalytics table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.UpgradeAnalyticsLinksDBIndexes);
	}
}
