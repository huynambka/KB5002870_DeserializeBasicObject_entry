using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class AppManagementAddAppPrincipalUserRevocationsTable : AppManagementServiceDatabaseAction
{
	public override string Description => "Add AppPrincipalUserPerms Table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPAppManagementSqlSchemaUpgradeActions.AddAppPrincipalUserRevocationsTable();
}
