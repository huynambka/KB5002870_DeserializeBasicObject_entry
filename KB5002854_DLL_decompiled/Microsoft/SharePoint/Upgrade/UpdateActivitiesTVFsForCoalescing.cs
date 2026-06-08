using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.154.0")]
internal class UpdateActivitiesTVFsForCoalescing : SPContentDatabaseAction
{
	public override string Description => "Update Activities TVFs for coalescing.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateActivitiesTVFsForCoalescing();
}
