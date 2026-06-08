using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.102.0")]
internal class AddTenantRoutingSettingsInSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add Tenant Routing Settings to Search Subscription Settings Table.";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(36549585u, string.Format(CultureInfo.InvariantCulture, "Add Tenant Routing Settings to Search Subscription Settings Table '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddTenantRoutingSettingsInSettingsDB);
	}
}
