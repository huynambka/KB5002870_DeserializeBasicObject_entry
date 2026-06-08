using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.4.0")]
internal class AddExtensionMapVersion : SPSiteMapDatabaseAction
{
	public override string Description => "Add a version column to extension map";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSiteMapSchemaUpgradeActions.AddVersionColumn();
}
