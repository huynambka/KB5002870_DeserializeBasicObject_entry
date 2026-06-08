using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.80.0")]
internal class AlterPropertyMappingsPending : SearchAdminDatabaseAction
{
	public override string Description => "Change the index and foreign keys in table MSSSchemaPropertyMappingsPending";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455691u, string.Format(CultureInfo.InvariantCulture, "Change index and keys in MSSSchemaPropertyMappingsPending changes on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AlterPropertyMappingsPending);
	}
}
