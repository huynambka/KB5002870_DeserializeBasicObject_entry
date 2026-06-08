using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.98.0")]
internal class AddTVFScheduledWorkItemsOnId : SPContentDatabaseAction
{
	public override string Description => "Add AddTVFScheduledWorkItemsOnId to ScheduledWorkItems table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVFScheduledWorkItemsOnId();
}
