using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.11.0")]
internal class QueryRuleSchemaUpgrade : SearchAdminDatabaseAction
{
	public override string Description => "Add tables/data for query rules.";

	public override void Upgrade()
	{
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeScriptForFederationAndQueryRulesSchema);
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.CreateOOBOwner);
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GetFederationOobDataProvisioningScriptForUpgrade(0));
	}
}
