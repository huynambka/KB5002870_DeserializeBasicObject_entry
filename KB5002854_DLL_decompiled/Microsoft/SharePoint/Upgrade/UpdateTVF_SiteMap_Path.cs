using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.3.0")]
internal class UpdateTVF_SiteMap_Path : SPSiteMapDatabaseAction
{
	public override string Description => "Update TVF LockHints for UpdateTVF_SiteMap_Path.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSiteMapSchemaUpgradeActions.UpdateTVF_SiteMap_Path();
}
