using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.53.0")]
internal class UpgradeForLocalizationOfQueryRules : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade for localization of Query Rules";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455636u, string.Format(CultureInfo.InvariantCulture, "Upgrade for localization of Query Rules in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeForLocalizationOfQueryRules);
	}
}
