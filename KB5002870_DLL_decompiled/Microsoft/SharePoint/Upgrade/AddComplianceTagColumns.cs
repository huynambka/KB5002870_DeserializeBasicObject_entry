using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.90.0")]
internal class AddComplianceTagColumns : SPContentDatabaseAction
{
	public override string Description => "Add ComplianceTag and ComplianceFlags columns to AllDocs table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddComplianceTagColumns();
}
