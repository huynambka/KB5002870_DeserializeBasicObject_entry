using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.177.0")]
internal class EditorialControlUpgradeRecsTemplateAndPopularSort : SearchAdminDatabaseAction
{
	public override string Description => "Update RecommendedItems query template to include Additional Filter. Update name of Fill In Query Rule. Sort the Popular Result Source's results on ViewsRecent instead of Rank.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457633u, string.Format(CultureInfo.InvariantCulture, "Update RecommendedItems query template to include Additional Filter. Update name of Fill In Query Rule. Sort the Popular Result Source's results on ViewsRecent instead of Rank. All in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeEditorialControlVersion5());
	}
}
