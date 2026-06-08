using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.119.0")]
internal class AddTVFPermsUniquePermissionsPaged : SPContentDatabaseAction
{
	public override string Description => "Add TVF Perms Unique Permissions Paged";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVFPermsUniquePermissionsPaged();
}
