using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.125.0")]
internal class UpdateMSSQLogSessionTables_RenameDFConstraintAndAlterColumn : SearchAdminDatabaseAction
{
	public override string Description => "Renames the default constraints and alters IsImported column.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455763u, string.Format(CultureInfo.InvariantCulture, "Renames default constraints and alters IsImported column in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateMSSQLogSessionSearchCounts_RenameDFConstraintAndAlterColumn);
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpdateMSSQLogSessionOwners_RenameDFConstraintAndAlterColumn);
	}
}
