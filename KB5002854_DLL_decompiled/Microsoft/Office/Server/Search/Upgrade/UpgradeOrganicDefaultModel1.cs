using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.184.0")]
internal class UpgradeOrganicDefaultModel1 : SearchAdminDatabaseAction
{
	public override string Description => "Update the RankingModelXml for the OOB Organic default model";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457668u, string.Format(CultureInfo.InvariantCulture, "UpgradeOrganicDefaultModel1 in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.O15RelevanceUpgrade1Script);
	}
}
