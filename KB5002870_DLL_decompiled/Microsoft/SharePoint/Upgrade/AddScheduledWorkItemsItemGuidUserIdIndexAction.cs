using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.152.0")]
internal class AddScheduledWorkItemsItemGuidUserIdIndexAction : SPContentDatabaseAction
{
	public override string Description => "Add ItemGuidUserIdIndex column to the ScheduledWorkItems table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddScheduledWorkItemsItemGuidUserIdIndex();
}
