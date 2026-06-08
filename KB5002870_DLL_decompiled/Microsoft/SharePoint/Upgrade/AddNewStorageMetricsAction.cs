using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.80.0")]
internal class AddNewStorageMetricsAction : SPContentDatabaseAction
{
	public override string Description => "Add new storage metrics columns.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddNewStorageMetricsColumns();
}
