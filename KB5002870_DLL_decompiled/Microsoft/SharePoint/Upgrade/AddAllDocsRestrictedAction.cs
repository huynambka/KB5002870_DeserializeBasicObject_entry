using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.64.0")]
internal class AddAllDocsRestrictedAction : SPContentDatabaseAction
{
	public override string Description => "Add Restricted column to AllDocs table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddAllDocsRestrictedColumn();
}
