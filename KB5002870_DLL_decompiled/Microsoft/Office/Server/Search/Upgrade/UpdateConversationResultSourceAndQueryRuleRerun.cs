using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.141.0")]
internal class UpdateConversationResultSourceAndQueryRuleRerun : SearchAdminDatabaseAction
{
	public override string Description => "Rerun update conversation result source and Microblog query rule.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(24971080u, string.Format(CultureInfo.InvariantCulture, "{0} on database '{1}'.", new object[2]
		{
			((SPAction)this).Description,
			base.DatabaseSequence.SearchDatabase.FullName
		}));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBQueryRulesConfiguration());
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateMicroblogItemResultTypeRule);
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GetConversationsOobDataProvisioningScript());
	}
}
