using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.143.0")]
internal class AddDocStreamsContentTVPForCompression : SPContentDatabaseAction
{
	public override string Description => "Add a TVP to make updating docstream rows with compression blobs.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDocStreamsContentTVPForCompression();
}
