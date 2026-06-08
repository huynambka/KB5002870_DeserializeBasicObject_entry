using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.142.1")]
internal class AddUpdateSiteComplianceIndexes : SPContentDatabaseAction
{
	public override string Description => "Add extra index on ISComplianceTagUpdated column.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddUpdatedComplianceTagIndex();
}
