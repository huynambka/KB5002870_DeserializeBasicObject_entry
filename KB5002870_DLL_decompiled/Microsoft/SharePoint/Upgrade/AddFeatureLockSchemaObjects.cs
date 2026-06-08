using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.85.0")]
internal class AddFeatureLockSchemaObjects : SPContentDatabaseAction
{
	public override string Description => "Add FeatureLock schema objects.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddFeatureLockTable();
}
