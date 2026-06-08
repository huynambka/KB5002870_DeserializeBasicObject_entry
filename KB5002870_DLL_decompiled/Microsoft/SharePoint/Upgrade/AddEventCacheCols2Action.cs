using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.71.0")]
internal class AddEventCacheCols2Action : SPContentDatabaseAction
{
	public override string Description => "Add Text0 and OriginatorId columns to EventCache table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddEventCacheCols2();
}
