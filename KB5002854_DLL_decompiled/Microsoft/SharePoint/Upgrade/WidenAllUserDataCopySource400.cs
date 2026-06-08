using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.10")]
internal class WidenAllUserDataCopySource400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllUserData tp_CopySource to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllUserDataCopySource400();
}
