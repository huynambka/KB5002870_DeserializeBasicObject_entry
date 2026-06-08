using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.14.0")]
internal class AddDateRowAddedCol : SPContentDatabaseAction
{
	public override string Description => "Add DateRowAdded to AllSites.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDateRowAddedCol();
}
