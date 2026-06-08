using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.6.0")]
internal class AddIndexOnVersionColumnExtensionMapTable : SPSiteMapDatabaseAction
{
	public override string Description => "Add an index on version column in ExtensionMap table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSiteMapSchemaUpgradeActions.AddIndexOnVersionColumnExtensionMapTable();
}
