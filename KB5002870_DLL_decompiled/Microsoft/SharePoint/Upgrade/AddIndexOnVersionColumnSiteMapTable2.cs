using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.8.0")]
internal class AddIndexOnVersionColumnSiteMapTable2 : SPConfigurationDatabaseAction
{
	public override string Description => "Add an index on version column in sitemap table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPConfigDBSqlSchemaUpgradeActions.AddIndexOnVersionColumnSiteMapTable();
}
