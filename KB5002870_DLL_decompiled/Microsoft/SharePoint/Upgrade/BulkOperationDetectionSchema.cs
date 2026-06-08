using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.147.0")]
internal class BulkOperationDetectionSchema : SPContentDatabaseAction
{
	public override string Description => "Add a TVF";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.BulkOperationDetectionSchema();
}
