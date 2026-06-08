using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.129.0")]
internal class AddSiteSessionsTables : SPContentDatabaseAction
{
	public override string Description => "Add SiteSessions and SiteSessionsData table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSiteSessionsTable();
}
