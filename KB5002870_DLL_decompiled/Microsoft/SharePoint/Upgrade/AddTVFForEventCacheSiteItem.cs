using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.89.0")]
internal class AddTVFForEventCacheSiteItem : SPContentDatabaseAction
{
	public override string Description => "Add TVF function for Event Cache Web query.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_EventCache_SiteGEQIdLTId();
}
