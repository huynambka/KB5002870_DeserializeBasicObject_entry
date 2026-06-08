using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.50.0")]
internal class AddAllDocVersionEvents : SPContentDatabaseAction
{
	public override string Description => "Add DocVersionEvents table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDocVersionEventsTable();
}
