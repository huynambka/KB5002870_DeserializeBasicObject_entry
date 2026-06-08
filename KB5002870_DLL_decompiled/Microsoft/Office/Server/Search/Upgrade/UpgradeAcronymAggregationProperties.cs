using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.29.0")]
internal class UpgradeAcronymAggregationProperties : SearchAdminDatabaseAction
{
	public override string Description => "Upgrade Property Schema for Acronym Aggregation Properties";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455582u, string.Format(CultureInfo.InvariantCulture, "Executing upgrade script UpgradeAcronymAggregationProperties on database {0}", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchAdminSqlScripts.UpgradeAcronymAggregationProperties);
		((SPAction)this).Log.DebugTag(2455583u, "Finished executing upgrade script UpgradeAcronymAggregationProperties.");
	}
}
