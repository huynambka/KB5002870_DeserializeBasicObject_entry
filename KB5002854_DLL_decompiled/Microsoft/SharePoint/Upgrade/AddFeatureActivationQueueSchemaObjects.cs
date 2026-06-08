using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.87.0")]
internal class AddFeatureActivationQueueSchemaObjects : SPContentDatabaseAction
{
	public override string Description => "Add FeatureActivationQueue schema objects.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddFeatureActivationQueueTable();
}
