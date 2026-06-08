using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.46.0")]
internal class AddRecommendationRankingModel : SearchAdminDatabaseAction
{
	public override string Description => "AddRecommendationRankingModel";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455629u, string.Format(CultureInfo.InvariantCulture, "AddRecommendationRankingModel in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.RecommendationsRelevanceUpgradeScript);
	}
}
