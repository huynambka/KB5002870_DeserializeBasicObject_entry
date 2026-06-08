using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.87.0")]
internal class AddRealmColumnToSearchSubscriptionSettingsTableInSearchSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add Realm column to Search Subscription Settings Table";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(24158996u, string.Format(CultureInfo.InvariantCulture, "Add Realm column to Search Subscription Settings Table in SearchSettings database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddRealmColumnToSearchSubscriptionSettingsTableSql);
	}
}
