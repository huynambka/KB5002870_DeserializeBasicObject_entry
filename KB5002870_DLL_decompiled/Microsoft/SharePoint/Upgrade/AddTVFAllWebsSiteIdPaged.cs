using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.61.0")]
internal class AddTVFAllWebsSiteIdPaged : SPContentDatabaseAction
{
	public override string Description => "Add TVF AllWebs SiteId Paged";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_AllWebs_SiteIdPaged();
}
