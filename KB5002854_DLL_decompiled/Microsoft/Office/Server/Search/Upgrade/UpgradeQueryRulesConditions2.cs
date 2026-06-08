using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.168.0")]
internal class UpgradeQueryRulesConditions2 : SearchAdminDatabaseAction
{
	public override string Description => "Update query rule conditions for all file types";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457624u, string.Format(CultureInfo.InvariantCulture, "UpgradeQueryRulesConditions2 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBQueryRulesConfiguration());
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GetConversationsOobDataProvisioningScript());
	}
}
