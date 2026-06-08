using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.57.0")]
internal class WidenAllLinksTargetLeafName256 : SPContentDatabaseAction
{
	public override string Description => "Widen AllLinks TargetLeafName to 256.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllLinksTargetLeafName256();
}
