using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class AppManagementAddAppPrincipalUserPermsTable : AppManagementServiceDatabaseAction
{
	public override string Description => "Add AppPrincipalUserPerms Table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserPermsTable();
}
