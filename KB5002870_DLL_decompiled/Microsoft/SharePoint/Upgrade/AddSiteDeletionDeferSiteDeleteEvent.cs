using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.73.0")]
internal class AddSiteDeletionDeferSiteDeleteEvent : SPContentDatabaseAction
{
	public override string Description => "Add DeferSiteDeleteEvent column to SiteDeletion table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSiteDeletionDeferSiteDeleteEventCol();
}
