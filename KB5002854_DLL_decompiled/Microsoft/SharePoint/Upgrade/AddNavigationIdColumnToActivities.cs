using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.121.0")]
internal class AddNavigationIdColumnToActivities : SPContentDatabaseAction
{
	public override string Description => "Add NavigationId to Activity table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddNavigationIdColumn();
}
