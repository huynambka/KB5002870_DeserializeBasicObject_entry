using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class ModifyMssConfigurationTableForO16Upgrader : SearchAdminDatabaseAction
{
	public override string Description => "Updating MSSConfiguration for 16, ie updating COM progids for 16 and paths for 16";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2757380u, string.Format(CultureInfo.InvariantCulture, "Updating MSSConfiguration for O16 in database {0}", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.ModifyMssConfigurationTableForO16);
	}
}
