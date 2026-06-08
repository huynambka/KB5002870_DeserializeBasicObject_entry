using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.3.0")]
internal class PageImpressionTablesAddPropertisLinksDB : SearchLinksDatabaseAction
{
	public override string Description => "Add properties to PageImpressionTables";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466462u, string.Format(CultureInfo.InvariantCulture, "Add properties to PageImpressionTables '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchLinksSqlScripts.PageImpressionTablesAddPropertisLinksDBCmdString);
	}
}
