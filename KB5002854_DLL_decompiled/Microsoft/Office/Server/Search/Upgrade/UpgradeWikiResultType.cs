using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.141.0")]
internal class UpgradeWikiResultType : SearchAdminDatabaseAction
{
	public override string Description => "UpgradeWikiResultType";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455777u, string.Format(CultureInfo.InvariantCulture, "UpgradeWikiResultType in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBQueryRulesConfiguration());
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.ProvisionOOBResultTypes);
	}
}
