using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.201.0")]
internal class AddConnectionStringsColumnToMssCrawlStores : SearchAdminDatabaseAction
{
	public override string Description => "AddConnectionStringsColumnToMssCrawlStores.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457685u, string.Format(CultureInfo.InvariantCulture, "Update AddConnectionStringsColumnToMssCrawlStores in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddConnectionStringsColumnToMssCrawlStores);
	}
}
