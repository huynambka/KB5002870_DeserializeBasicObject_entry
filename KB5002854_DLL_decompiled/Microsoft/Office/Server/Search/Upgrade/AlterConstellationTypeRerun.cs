using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.140.0")]
internal class AlterConstellationTypeRerun : SearchAdminDatabaseAction
{
	public override string Description => "Rerun change type of column ConstellationType from tinyint NULL to int NOT NULL in the table MSSTopologyState and set the default value to 0";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(24971079u, "{0} in database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		});
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.SetAllNullValueConstellationTypesToZeroIdempotent);
	}
}
