using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.82.0")]
internal class AddEventUrlUseAction : SPContentDatabaseAction
{
	public override string Description => "Add UrlUse column to EventReceivers table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddEventUrlUse();
}
