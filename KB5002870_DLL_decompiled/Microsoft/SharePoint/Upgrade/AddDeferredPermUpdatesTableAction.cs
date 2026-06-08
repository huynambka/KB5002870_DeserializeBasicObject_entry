using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.69.0")]
internal class AddDeferredPermUpdatesTableAction : SPContentDatabaseAction
{
	public override string Description => "Creates the DeferredPermUpdates table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDeferredPermUpdatesTable();
}
