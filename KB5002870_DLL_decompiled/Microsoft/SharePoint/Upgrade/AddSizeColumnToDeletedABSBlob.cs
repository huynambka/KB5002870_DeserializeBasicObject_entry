using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.46.0")]
internal class AddSizeColumnToDeletedABSBlob : SPContentDatabaseAction
{
	public override string Description => "Add AddSizeColumnToDeletedABSBlob";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSizeColumnToDeletedABSBlob();
}
