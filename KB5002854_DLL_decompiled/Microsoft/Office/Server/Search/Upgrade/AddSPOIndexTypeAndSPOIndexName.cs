using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.10.0")]
internal class AddSPOIndexTypeAndSPOIndexName : SearchGathererDatabaseAction
{
	public override string Description => "Add SPOIndexType and SPOIndexName to MSSCrawlURL";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(7619917u, string.Format(CultureInfo.InvariantCulture, "Adding SPOIndexType and SPOIndexName to MSSCrawlURL '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.AddSPOIndexTypeAndSPOIndexName);
	}
}
