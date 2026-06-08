using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.72.0")]
internal class AddEventCacheExColsAction : SPContentDatabaseAction
{
	public override string Description => "Add Text0 column to EventCacheEx table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddEventCacheExCols();
}
