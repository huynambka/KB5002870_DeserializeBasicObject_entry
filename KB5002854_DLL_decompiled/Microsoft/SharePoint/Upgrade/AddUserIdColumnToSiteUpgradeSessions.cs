using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.29.0")]
internal class AddUserIdColumnToSiteUpgradeSessions : SPContentDatabaseAction
{
	public override string Description => "Add UserId Column to SiteUpgradeSessions table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddUserIdColumnToSiteUpgradeSessions();
}
