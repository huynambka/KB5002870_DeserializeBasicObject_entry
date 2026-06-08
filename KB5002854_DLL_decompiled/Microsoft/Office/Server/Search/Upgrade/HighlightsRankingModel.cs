using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.9.0")]
internal class HighlightsRankingModel : SearchAdminDatabaseAction
{
	public override string Description => "Adding ranking model for document highlights.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(4334097u, string.Format(CultureInfo.InvariantCulture, "Add HighlightsRankingModel in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(RelevanceSqlScripts.HighlightsRankingModelUpgradeScript);
	}
}
