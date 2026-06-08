using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.6")]
internal class WidenAllDocsParentLeafName400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllDocs ParentLeafName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllDocsParentLeafName400();
}
