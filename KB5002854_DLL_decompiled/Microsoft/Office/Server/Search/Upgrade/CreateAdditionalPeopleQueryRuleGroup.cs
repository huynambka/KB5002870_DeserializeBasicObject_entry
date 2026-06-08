using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.132.0")]
internal class CreateAdditionalPeopleQueryRuleGroup : SearchAdminDatabaseAction
{
	public override string Description => "Creates a new query rule group for people name and popular queries in organic search.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455770u, string.Format(CultureInfo.InvariantCulture, "Creates a new query rule group for people name and popular queries in organic search '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForAdditionalOOBPeopleQueryRuleGroups());
	}
}
