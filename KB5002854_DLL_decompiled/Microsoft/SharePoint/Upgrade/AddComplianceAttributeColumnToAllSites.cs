using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.124.0")]
internal class AddComplianceAttributeColumnToAllSites : SPContentDatabaseAction
{
	public override string Description => "Add ComplianceAttribute column to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddComplianceAttributeColumnToAllSites();
}
