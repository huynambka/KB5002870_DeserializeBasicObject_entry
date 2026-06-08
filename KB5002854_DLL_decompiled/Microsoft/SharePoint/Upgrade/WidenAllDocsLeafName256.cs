using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.54.0")]
internal class WidenAllDocsLeafName256 : SPContentDatabaseAction
{
	public override string Description => "Widen AllDocs LeafName to 256.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllDocsLeafName256();
}
