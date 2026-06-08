using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.121.0")]
internal class UpdateQueryRulesAndGroupsCreationDate : SearchAdminDatabaseAction
{
	public override string Description => "Update QueryRules and QueryRuleGroups tables with creation date";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455759u, string.Format(CultureInfo.InvariantCulture, "Update QueryRules and QueryRuleGroups tables with creation date in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpdateQueryRulesAndGroupsCreationDate);
	}
}
