using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.47.0")]
internal class UpgradeAdditionalOOBPeopleIntents : SearchAdminDatabaseAction
{
	public override string Description => "Provisions OOB Name and Expertise Intents for People Source";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455630u, string.Format(CultureInfo.InvariantCulture, "Provisions OOB Name and Expertise Intents for People Source in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForAdditionalOOBPeopleQueryRulesConfiguration());
	}
}
