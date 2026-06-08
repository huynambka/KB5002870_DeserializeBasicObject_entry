using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.8.0")]
internal class ChangeIDTypeLinksDB : SearchLinksDatabaseAction
{
	public override string Description => "Change type of ID column in MSSSearchAnalytics table from nvarchar to bigint";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466467u, string.Format(CultureInfo.InvariantCulture, "Changing type of ID column in MSSSearchAnalytics table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.ChangeIdTypeSearchAnalyticsLinksDB);
	}
}
