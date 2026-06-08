using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.15.0")]
internal class AddPriorityColumnToSiteUpgradeSessions : SPContentDatabaseAction
{
	public override string Description => "Add Priority Column to SiteUpgradeSessions table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddPriorityColumnToSiteUpgradeSessions();
}
