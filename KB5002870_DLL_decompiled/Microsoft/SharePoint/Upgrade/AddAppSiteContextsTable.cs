using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class AddAppSiteContextsTable : SPAppManagementExtensionUpgradeAction
{
	public override string Description => "Add AppSiteContexts Table";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPAppManagementSqlSchemaUpgradeActions.AddAppSiteContextsTable();
}
