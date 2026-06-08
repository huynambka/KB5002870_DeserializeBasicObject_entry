using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.68.0")]
internal class UpgradeOOBResultTypes : SearchAdminDatabaseAction
{
	public override string Description => "Adds the out-of-box Result Types to the search database";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455651u, string.Format(CultureInfo.InvariantCulture, "Adding built-in result types in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeOOBResultTypes);
	}
}
