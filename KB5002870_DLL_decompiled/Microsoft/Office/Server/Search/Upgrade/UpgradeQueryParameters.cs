using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.152.0")]
internal class UpgradeQueryParameters : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade query parameters tables";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2457608u, string.Format(CultureInfo.InvariantCulture, "Update query parameters on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.UpgradeQueryParameters);
	}
}
