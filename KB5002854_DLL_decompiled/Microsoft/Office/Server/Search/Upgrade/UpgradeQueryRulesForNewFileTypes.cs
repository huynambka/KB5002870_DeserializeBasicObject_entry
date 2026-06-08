using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.97.0")]
internal class UpgradeQueryRulesForNewFileTypes : SearchAdminDatabaseAction
{
	public override string Description => "Add query rules for new file types (pdf, zip, visio, wiki, blog)";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455707u, string.Format(CultureInfo.InvariantCulture, "UpgradeQueryRulesForNewFileTypes in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GetScriptForUpdatingOrderOfSitePropertyQueryCondition());
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.GenerateScriptForOOBQueryRulesConfiguration());
	}
}
