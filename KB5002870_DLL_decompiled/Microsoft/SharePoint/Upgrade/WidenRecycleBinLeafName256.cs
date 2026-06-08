using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.58.0")]
internal class WidenRecycleBinLeafName256 : SPContentDatabaseAction
{
	public override string Description => "Widen RecycleBin LeafName to 256.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenRecycleBinLeafName256();
}
