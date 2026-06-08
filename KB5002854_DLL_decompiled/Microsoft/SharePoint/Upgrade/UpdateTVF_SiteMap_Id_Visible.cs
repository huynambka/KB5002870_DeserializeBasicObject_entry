using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.2.0")]
internal class UpdateTVF_SiteMap_Id_Visible : SPSiteMapDatabaseAction
{
	public override string Description => "Update TVF LockHints for UpdateTVF_SiteMap_Id_Visible.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSiteMapSchemaUpgradeActions.UpdateTVF_SiteMap_Id_Visible();
}
