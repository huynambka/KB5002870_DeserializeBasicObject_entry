using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.100.0")]
internal class AddLockHintsForWnsAction : SPContentDatabaseAction
{
	public override string Description => "Add lock hints for WNS.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLockHintsForWns();
}
