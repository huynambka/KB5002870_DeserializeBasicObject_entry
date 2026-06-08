using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.26.0")]
internal class AddABSSupportAddDeleteTable : SPContentDatabaseAction
{
	public override string Description => "Add DeletedABSBlob table ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDeletedABSBlobTable();
}
