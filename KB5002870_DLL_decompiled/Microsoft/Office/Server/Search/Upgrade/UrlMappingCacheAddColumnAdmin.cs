using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.159.0")]
internal class UrlMappingCacheAddColumnAdmin : SearchAdminDatabaseAction
{
	public override string Description => "Add column SiteCollectionHash to UrlMapCaching DB table.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(0u, "Add column SiteCollectionHash to UrlMapCaching DB table.");
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.AddColumnSiteCollectionHash);
	}
}
