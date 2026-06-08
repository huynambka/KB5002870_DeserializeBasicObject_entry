using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.120.0")]
internal class AddUniquePayloadIdColumnAndIndexToScheduledWorkItems : SPContentDatabaseAction
{
	public override string Description => "Add UniquePayloadId Column and Index to ScheduledWorkItems table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddUniquePayloadIdColumnAndIndexToScheduledWorkItems();
}
