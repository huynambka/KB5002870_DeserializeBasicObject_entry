using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.35")]
internal class WidenRecycleBinTitle400 : SPContentDatabaseAction
{
	public override string Description => "Widen RecycleBin Title to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenRecycleBinTitle400();
}
