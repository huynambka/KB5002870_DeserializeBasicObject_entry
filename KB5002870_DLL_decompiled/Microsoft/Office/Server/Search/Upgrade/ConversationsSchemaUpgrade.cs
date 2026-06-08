using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.211.0")]
internal class ConversationsSchemaUpgrade : SearchAdminDatabaseAction
{
	public override string Description => "Provisions or updates federated transforms and intents for conversations.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457632u, string.Format(CultureInfo.InvariantCulture, "Provision or udpate federated transforms and intents for conversations in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBConversationsQueryRulesConfiguration());
	}
}
