using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.92.0")]
internal class AddComplianceTagForRemoveTVF : SPContentDatabaseAction
{
	public override string Description => "Add ComplianceTag TVF  to AllDocs table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddComplianceTagForRemoveTVF();
}
