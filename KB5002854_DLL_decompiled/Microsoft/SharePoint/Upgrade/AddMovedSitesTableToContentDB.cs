using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.134.0")]
internal class AddMovedSitesTableToContentDB : SPContentDatabaseAction
{
	public override string Description => "Add MovedSites table, TVFs.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddMovedSitesTable();
}
