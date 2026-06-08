using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.134.0")]
internal class UpgradeQueryRulesConditions1 : SearchAdminDatabaseAction
{
	public override string Description => "Update query rule conditions for all file types";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455772u, string.Format(CultureInfo.InvariantCulture, "UpgradeQueryRulesConditions1 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBQueryRulesConfiguration());
	}
}
