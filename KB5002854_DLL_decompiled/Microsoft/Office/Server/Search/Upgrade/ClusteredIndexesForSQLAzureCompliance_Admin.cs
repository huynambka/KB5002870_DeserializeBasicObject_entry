using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.0.1")]
internal class ClusteredIndexesForSQLAzureCompliance_Admin : SearchAdminDatabaseAction
{
	public override string Description => "Add clustered indexes to Admin DB tables for SQL Azure compliance";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455516u, string.Format(CultureInfo.InvariantCulture, "Add clustered indexes to Admin DB tables for SQL Azure compliance changes on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.ClusteredIndexesAdminDBForSQLAzureCompliance);
	}
}
