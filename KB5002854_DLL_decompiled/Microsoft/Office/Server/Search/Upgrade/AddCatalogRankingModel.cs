using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.58.0")]
internal class AddCatalogRankingModel : SearchAdminDatabaseAction
{
	public override string Description => "AddCatalogRankingModel";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455640u, string.Format(CultureInfo.InvariantCulture, "AddCatalogRankingModel in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.CatalogRelevanceUpgradeScript);
	}
}
