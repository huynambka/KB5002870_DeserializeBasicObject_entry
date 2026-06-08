using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.9.0")]
internal class AddMovedSitesTableToConfigurationDatabase : SPConfigurationDatabaseAction
{
	public override string Description => "Add MovedSites table, TVFs.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPConfigDBSqlSchemaUpgradeActions.AddMovedSitesTable();
}
