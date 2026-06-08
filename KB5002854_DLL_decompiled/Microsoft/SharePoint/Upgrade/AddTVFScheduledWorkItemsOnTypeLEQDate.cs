using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.43.0")]
internal class AddTVFScheduledWorkItemsOnTypeLEQDate : SPContentDatabaseAction
{
	public override string Description => "Add TVF_ScheduledWorkItems_OnTypeLEQDate";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVFScheduledWorkItemsOnTypeLEQDate();
}
