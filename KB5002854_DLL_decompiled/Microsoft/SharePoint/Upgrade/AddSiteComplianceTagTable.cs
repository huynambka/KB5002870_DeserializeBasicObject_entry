using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.93.0")]
internal class AddSiteComplianceTagTable : SPContentDatabaseAction
{
	public override string Description => "Add SitesComplianceTag table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSiteComplianceTagTable();
}
