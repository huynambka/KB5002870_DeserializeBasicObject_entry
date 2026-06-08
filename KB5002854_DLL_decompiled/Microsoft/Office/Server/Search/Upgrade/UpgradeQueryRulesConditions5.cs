using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.218.0")]
internal class UpgradeQueryRulesConditions5 : SearchAdminDatabaseAction
{
	public override string Description => "Update query rule action more links";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2484429u, string.Format(CultureInfo.InvariantCulture, "UpgradeQueryRulesConditions5 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBQueryRulesConfiguration());
	}
}
