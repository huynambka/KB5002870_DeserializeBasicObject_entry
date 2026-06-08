using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.86.0")]
internal class AddFeaturesToActivateAsyncColumn : SPContentDatabaseAction
{
	public override string Description => "Add FeaturesToActivateAsync column to SiteMasters table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddFeaturesToActivateAsyncColumn();
}
