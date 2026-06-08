using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.5")]
internal class WidenAllDocsLeafName400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllDocs LeafName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllDocsLeafName400();
}
