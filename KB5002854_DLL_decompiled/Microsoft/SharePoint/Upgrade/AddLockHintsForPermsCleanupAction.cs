using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.114.0")]
internal class AddLockHintsForPermsCleanupAction : SPContentDatabaseAction
{
	public override string Description => "Add lock hints for limited perms cleanup.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLockHintsForPermsCleanup();
}
