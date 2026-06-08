using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class AddErrorCountToMSSCrawlURLReport : SearchGathererDatabaseAction
{
	public override string Description => "Add 'ErrorCount' column to the MSSCrawlURLReport table.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4253312u, string.Format(CultureInfo.InvariantCulture, "Add 'ErrorCount' column to the MSSCrawlURLReport table on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.AddErrorCountToMSSCrawlURLReport);
	}
}
