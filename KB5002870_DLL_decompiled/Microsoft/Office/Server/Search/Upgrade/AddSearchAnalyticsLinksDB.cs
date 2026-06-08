using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.5.0")]
internal class AddSearchAnalyticsLinksDB : SearchLinksDatabaseAction
{
	public override string Description => "Adds MSSSearchAnalytics table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466464u, string.Format(CultureInfo.InvariantCulture, "Add MSSSearchAnalytics table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.AddSearchAnalyticsLinksDB);
	}
}
