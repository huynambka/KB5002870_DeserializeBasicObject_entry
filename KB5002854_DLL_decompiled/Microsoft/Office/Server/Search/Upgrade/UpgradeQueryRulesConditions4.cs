using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.188.0")]
internal class UpgradeQueryRulesConditions4 : SearchAdminDatabaseAction
{
	public override string Description => "Update query rule action for wiki";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457672u, string.Format(CultureInfo.InvariantCulture, "UpgradeQueryRulesConditions4 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBQueryRulesConfiguration());
	}
}
