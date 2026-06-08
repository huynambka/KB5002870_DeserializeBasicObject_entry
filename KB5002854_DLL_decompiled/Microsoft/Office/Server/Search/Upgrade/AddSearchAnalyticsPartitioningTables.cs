using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.39.0")]
internal class AddSearchAnalyticsPartitioningTables : SearchAdminDatabaseAction
{
	public override string Description => "Add MSSSearchAnalyticsPartitioning table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455623u, string.Format(CultureInfo.InvariantCulture, "Add MSSSearchAnalyticsPartitioning table in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddSearchAnalyticsPartitioningTables);
	}
}
