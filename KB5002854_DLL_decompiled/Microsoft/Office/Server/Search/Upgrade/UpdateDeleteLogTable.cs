using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.8.0")]
internal class UpdateDeleteLogTable : SearchGathererDatabaseAction
{
	public override string Description => "Add missing columns to MSSCrawlDeletedURLLog table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(5280392u, string.Format(CultureInfo.InvariantCulture, "Adding missing columns to MSSCrawlDeletedURLLog table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.UpdateDeleteLogTable);
	}
}
