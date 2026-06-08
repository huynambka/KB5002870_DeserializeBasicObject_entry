using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.78.0")]
internal class AddRecycleBinThirdStageTVFsAction : SPContentDatabaseAction
{
	public override string Description => "Adds/Updates the RecycleBin TVFs with Stage 3 information.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateRecycleBin3TVFs();
}
