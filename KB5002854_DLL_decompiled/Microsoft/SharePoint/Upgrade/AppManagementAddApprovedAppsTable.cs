using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.4.0")]
internal class AppManagementAddApprovedAppsTable : AppManagementServiceDatabaseAction
{
	public override string Description => "Add ApprovedApps Table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPAppManagementSqlSchemaUpgradeActions.AddApprovedAppsTable();
}
