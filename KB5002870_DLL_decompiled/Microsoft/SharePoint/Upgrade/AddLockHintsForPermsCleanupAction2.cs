using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.117.0")]
internal class AddLockHintsForPermsCleanupAction2 : SPContentDatabaseAction
{
	public override string Description => "Add more lock hints for limited perms cleanup.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLockHintsForPermsCleanup2();
}
