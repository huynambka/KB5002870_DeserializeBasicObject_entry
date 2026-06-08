using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.70.0")]
internal class AddAadPassThroughPolicyId : SPContentDatabaseAction
{
	public override string Description => "Add AadPassThroughPolicyId column to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddAllSitesAadPassThroughPolicyIdColumn();
}
