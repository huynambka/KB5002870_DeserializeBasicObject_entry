using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.80.0")]
internal class AlterConstellationType : SearchAdminDatabaseAction
{
	public override string Description => "Change type of column ConstellationType from tinyint NULL to int NOT NULL in the table MSSTopologyState and set the default value to 0";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(9180254u, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		});
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.SetAllNullValueConstellationTypesToZero);
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AlterConstellationTypeDatabaseType);
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddDefaultContraintToConstellationType);
	}
}
