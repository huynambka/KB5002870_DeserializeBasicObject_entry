using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.128.0")]
internal class AddUrlColumnToActivities : SPContentDatabaseAction
{
	public override string Description => "Add Url Column To Activities.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddUrlColumnToActivities();
}
