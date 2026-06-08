using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.103.0")]
internal class AddLockHintsForProcessStorageMetricsChangesV4 : SPContentDatabaseAction
{
	public override string Description => "Add lock hints for process storage metrics V4.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLockHintsForProcessStorageMetricsChangesV4();
}
