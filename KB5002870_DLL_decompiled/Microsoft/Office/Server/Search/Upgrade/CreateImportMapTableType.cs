using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.60.0")]
internal class CreateImportMapTableType : SearchAdminDatabaseAction
{
	public override string Description => "Create net table type MSSImportMapTableType";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455642u, string.Format(CultureInfo.InvariantCulture, "CreateImportMapTableType in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.CreateImportMapTableType);
	}
}
