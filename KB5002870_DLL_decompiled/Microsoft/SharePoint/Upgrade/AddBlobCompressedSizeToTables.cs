using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.144.0")]
internal class AddBlobCompressedSizeToTables : SPContentDatabaseAction
{
	public override string Description => "Add a compressed blob size column to deleted abs, docstream, and dead abs blobs tables.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddBlobCompressedSizeToTables();
}
