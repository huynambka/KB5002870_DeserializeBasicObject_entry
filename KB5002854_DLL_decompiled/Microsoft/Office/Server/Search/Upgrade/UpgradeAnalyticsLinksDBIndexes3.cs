using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.16.0")]
internal class UpgradeAnalyticsLinksDBIndexes3 : SearchLinksDatabaseAction
{
	public override string Description => "Add separate ID index and change clustering index to use RowID on the MSSSearchAnalytics table ";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466503u, string.Format(CultureInfo.InvariantCulture, "Add separate ID index and change clustering index to use RowID for the MSSSearchAnalytics table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.UpgradeAnalyticsLinksDBIndexes3);
	}
}
