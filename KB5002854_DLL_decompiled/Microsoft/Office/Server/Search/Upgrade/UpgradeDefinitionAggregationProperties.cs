using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.30.0")]
internal class UpgradeDefinitionAggregationProperties : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade Property Schema for Definition Aggregation Properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455584u, string.Format(CultureInfo.InvariantCulture, "Executing upgrade script UpgradeDefinitionAggregationProperties on database {0}", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpgradeDefinitionAggregationProperties);
		((SPAction)this).Log.DebugTag(2455585u, "Finished executing upgrade script UpgradeDefinitionAggregationProperties.");
	}
}
