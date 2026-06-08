using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.91.0")]
internal class AddComplianceTagIndexes : SPContentDatabaseAction
{
	public override string Description => "Add Filterd Index of ComplianceTag  columns to AllDocs table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddComplianceTagIndexes();
}
