using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.84.0")]
internal class AddListDataCorruptionCheckerLockHintsAction : SPContentDatabaseAction
{
	public override string Description => "Adds/Updates the lock hints needed for list data corruption checker.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddListDataCorruptionCheckerLockHints();
}
