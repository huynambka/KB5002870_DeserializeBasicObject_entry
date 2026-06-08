using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.77.0")]
internal class AddConstellationNameColumns : SearchAdminDatabaseAction
{
	public override string Description => "Add ConstellationName column to MSSSearchConfigs, MSSSearchTopology, MSSTopologyState Table and Update SearchConfigs and Lease sprocs to include ConstellationName";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(8943237u, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		});
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddConstellationNameColumnToConfigs);
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddConstellationNameColumnToLease);
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddConstellationNameTypeColumnToTopologyState);
		((SPAction)this).Log.DebugTag(8943238u, "Done updating tables, updating sprocs");
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateLeaseSprocs);
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateSearchConfigsSprocs);
	}
}
