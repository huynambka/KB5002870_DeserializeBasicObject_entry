using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.99.0")]
internal class AddAllowDenyListColumn : SPContentDatabaseAction
{
	public override string Description => "Add AllowDenyList column to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddAllSitesAllowDenyListColumn();
}
