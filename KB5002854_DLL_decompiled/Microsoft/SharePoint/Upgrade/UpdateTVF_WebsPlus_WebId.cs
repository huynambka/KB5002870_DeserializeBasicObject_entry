using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.62.0")]
internal class UpdateTVF_WebsPlus_WebId : SPContentDatabaseAction
{
	public override string Description => "Update TVF WebsPlus_WebId";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateTVF_WebsPlus_WebId();
}
