using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.127.0")]
internal class ProvisionSearchAnalyticsSettings : SearchAdminDatabaseAction
{
	public override string Description => "Create search analytics settings";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455765u, string.Format(CultureInfo.InvariantCulture, "Create search analytics settings on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.ProvisionSearchAnalyticsSettings);
	}
}
