using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.7.0")]
internal class AddMovedSitesTableToSiteMap : SPSiteMapDatabaseAction
{
	public override string Description => "Add MovedSites table, TVFs.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSiteMapSchemaUpgradeActions.AddMovedSitesTable();
}
