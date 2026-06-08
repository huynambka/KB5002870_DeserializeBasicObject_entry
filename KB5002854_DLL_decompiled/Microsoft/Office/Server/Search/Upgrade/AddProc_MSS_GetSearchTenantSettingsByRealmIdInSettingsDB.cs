using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.94.0")]
internal class AddProc_MSS_GetSearchTenantSettingsByRealmIdInSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add proc_MSS_GetSearchTenantSettingsByRealmId sproc";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(33662876u, string.Format(CultureInfo.InvariantCulture, "Add proc_MSS_GetSearchTenantSettingsByRealmId sproc in SearchSettings database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddProc_MSS_GetSearchTenantSettingsByRealmId);
	}
}
