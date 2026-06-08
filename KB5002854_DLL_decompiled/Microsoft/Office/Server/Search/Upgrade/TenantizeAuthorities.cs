using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.40.0")]
internal class TenantizeAuthorities : SearchAdminDatabaseAction
{
	public override string Description => "Add tenant id to click distance authorities";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455624u, string.Format(CultureInfo.InvariantCulture, "Add tenant id to click distance authorities in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.TenantizeRankingObjectModel);
	}
}
