using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.92.0")]
internal class AddProc_MSS_InitializeTenantInSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add Proc_MSS_InitializeTenant sproc for initial insertion of tenant IDs: SiteSubscriptionId and RealmId";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(25737173u, string.Format(CultureInfo.InvariantCulture, "Add Proc_MSS_InitializeTenant sproc for initial insertion of tenant IDs: SiteSubscriptionId and RealmId in SearchSettings database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddProc_MSS_InitializeTenant);
	}
}
