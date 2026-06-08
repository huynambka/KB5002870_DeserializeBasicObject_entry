using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.146.0")]
internal class AddCopyFileMetadataTVP : SPContentDatabaseAction
{
	public override string Description => "Adds TVP to assist copying a file with multiple versions.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddCopyFileMetadataTVP();
}
