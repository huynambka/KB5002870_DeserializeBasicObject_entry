using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.215.0")]
internal class UpgradeO15RankingModels : SearchAdminDatabaseAction
{
	public override string Description => "Update the RankingModelXml for the O15 OOB default models";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2484102u, string.Format(CultureInfo.InvariantCulture, "UpgradeOrganicDefaultModel1 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.O15RelevanceUpgrade2Script);
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.O15CatalogRelevanceUpgradeScript);
	}
}
