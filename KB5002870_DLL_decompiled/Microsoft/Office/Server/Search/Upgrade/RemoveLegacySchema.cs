using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.43.0")]
internal class RemoveLegacySchema : SearchAdminDatabaseAction
{
	public override string Description => "Remove legacy tables and columns from schema database";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455627u, string.Format(CultureInfo.InvariantCulture, "Remove legacy tables and columns from schema database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.RemoveLegacySchema);
	}
}
