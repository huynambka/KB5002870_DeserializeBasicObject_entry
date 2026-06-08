using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.107.0")]
internal class AddEventCacheModifiedByIdColumn : SPContentDatabaseAction
{
	public override string Description => "Add ModifiedById column to the EventCache table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddEventCacheModifiedByIdColumn();
}
