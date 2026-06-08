using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class SecondLevelColleaguesRankingModel : SearchAdminDatabaseAction
{
	public override string Description => "Adding ranking model for second level colleagues.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2762122u, string.Format(CultureInfo.InvariantCulture, "Add RankingModel for SecondLevelColleagues in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.SecondLevelColleaguesRelevanceUpgradeScript);
	}
}
