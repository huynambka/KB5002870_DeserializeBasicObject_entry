using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.76.0")]
internal class AddTVFForEventCacheListItem : SPContentDatabaseAction
{
	public override string Description => "Add TVF function for Event Cache List query.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_EventCache_ListGEQIdLTId();
}
