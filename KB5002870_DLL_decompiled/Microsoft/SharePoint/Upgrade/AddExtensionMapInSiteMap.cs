using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class AddExtensionMapInSiteMap : SPSiteMapDatabaseAction
{
	public override string Description => "Add mapping between database and service extensions";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSiteMapSchemaUpgradeActions.AddExtensionMapTable();
}
