using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.209.0")]
internal class UpgradePopularItemsQueryTemplate : SearchAdminDatabaseAction
{
	public override string Description => "Update popular items query template so that it handles searchTerms + allows to restrict on contenttypeid.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2480129u, string.Format(CultureInfo.InvariantCulture, "Update QueryTransform for Popular Items in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeEditorialControlVersion7());
	}
}
