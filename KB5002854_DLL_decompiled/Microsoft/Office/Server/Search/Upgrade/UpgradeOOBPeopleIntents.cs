using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.17.0")]
internal class UpgradeOOBPeopleIntents : SearchAdminDatabaseAction
{
	public override string Description => "Provisions the out-of-box JobTitle, Location, Department and PhoneNumber intents";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455560u, string.Format(CultureInfo.InvariantCulture, "Provisions the out-of-box JobTitle, Location, Department and PhoneNumber intents in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBPeopleQueryRulesConfiguration());
	}
}
