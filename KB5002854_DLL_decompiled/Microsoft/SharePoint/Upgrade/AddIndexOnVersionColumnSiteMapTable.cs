using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.5.0")]
internal class AddIndexOnVersionColumnSiteMapTable : SPSiteMapDatabaseAction
{
	public override string Description => "Add an index on version column in sitemap table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSiteMapSchemaUpgradeActions.AddIndexOnVersionColumnSiteMapTable();
}
