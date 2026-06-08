using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.138.0")]
internal class AddEventCacheInt2Column : SPContentDatabaseAction
{
	public override string Description => "Add Int2 column to the EventCache table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddEventCacheInt2Column();
}
