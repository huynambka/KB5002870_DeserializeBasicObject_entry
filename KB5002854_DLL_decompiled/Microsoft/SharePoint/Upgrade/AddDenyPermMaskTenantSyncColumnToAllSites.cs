using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.2.0")]
internal class AddDenyPermMaskTenantSyncColumnToAllSites : SPContentDatabaseAction
{
	public override string Description => "Add DenyPermMaskTenantSync Column To AllSites.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDenyPermMaskTenantSyncColumnToAllSites();
}
