using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.172.0")]
internal class UpgradeQueryRulesConditions3 : SearchAdminDatabaseAction
{
	public override string Description => "Update query rule conditions for conversations";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457628u, string.Format(CultureInfo.InvariantCulture, "UpgradeQueryRulesConditions3 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBQueryRulesConfiguration());
	}
}
