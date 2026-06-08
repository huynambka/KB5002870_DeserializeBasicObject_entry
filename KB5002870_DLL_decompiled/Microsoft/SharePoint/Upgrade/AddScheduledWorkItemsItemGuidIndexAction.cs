using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.149.0")]
internal class AddScheduledWorkItemsItemGuidIndexAction : SPContentDatabaseAction
{
	public override string Description => "Add ItemGuidIndex column to the ScheduledWorkItems table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddScheduledWorkItemsItemGuidIndex();
}
