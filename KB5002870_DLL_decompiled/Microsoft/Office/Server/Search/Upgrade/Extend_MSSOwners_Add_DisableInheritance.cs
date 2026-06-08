using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.204.0")]
internal class Extend_MSSOwners_Add_DisableInheritance : SearchAdminDatabaseAction
{
	public override string Description => "Add DisableInheritance column to MSSOwners";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2466521u, string.Format(CultureInfo.InvariantCulture, "Add DisableInheritance column to MSSOwners in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.Extend_MSSOwners_Add_DisableInheritance);
	}
}
