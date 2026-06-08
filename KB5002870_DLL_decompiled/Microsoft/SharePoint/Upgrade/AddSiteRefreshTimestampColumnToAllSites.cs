using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.97.0")]
internal class AddSiteRefreshTimestampColumnToAllSites : SPContentDatabaseAction
{
	public override string Description => "Add site refresh timestamp column";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSiteRefreshTimestampColumnToAllSites();
}
