using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class AppManagementAddAppSiteContextsTable : AppManagementServiceDatabaseAction
{
	public override string Description => "Add AppSiteContexts Table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPAppManagementSqlSchemaUpgradeActions.AddAppSiteContextsTable();
}
