using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.142.0")]
internal class AddUpdateSiteComplianceColumns : SPContentDatabaseAction
{
	public override string Description => "Add extra SitesComplianceTag columns.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddUpdatedComplianceTagColumns();
}
