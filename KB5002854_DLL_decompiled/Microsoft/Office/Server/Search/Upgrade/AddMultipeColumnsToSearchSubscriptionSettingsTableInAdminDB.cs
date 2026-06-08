using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.147.0")]
internal class AddMultipeColumnsToSearchSubscriptionSettingsTableInAdminDB : SearchAdminDatabaseAction
{
	public override string Description => "Add IsActive, IsReadOnly, SettingsVersion and LastUpdateTimeUtc column and related stored procedures to Search Subscription Settings Table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(25203490u, string.Format(CultureInfo.InvariantCulture, "Add IsActive, IsReadOnly, SettingsVersion and LastUpdateTimeUtc column and related stored procedures to Search Subscription Settings Table in SearchSettings database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddMultipeColumnsToSearchSubscriptionSettingsTableSql);
	}
}
