using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.33")]
internal class WidenRecycleBinLeafName400 : SPContentDatabaseAction
{
	public override string Description => "Widen RecycleBin LeafName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenRecycleBinLeafName400();
}
