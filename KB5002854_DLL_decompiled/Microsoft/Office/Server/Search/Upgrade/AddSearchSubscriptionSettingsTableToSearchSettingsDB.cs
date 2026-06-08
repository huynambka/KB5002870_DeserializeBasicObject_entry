using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("16.0.62.0")]
internal class AddSearchSubscriptionSettingsTableToSearchSettingsDB : SearchSettingsDatabaseAction
{
	public override string Description => "Add SearchSubscriptionSettingsTable to Search Settings DB";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(20304795u, string.Format(CultureInfo.InvariantCulture, "Add SearchSubscriptionSettingsTable on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchSettingsSqlScripts.AddSearchSubscriptionSettingsTableSql);
	}
}
