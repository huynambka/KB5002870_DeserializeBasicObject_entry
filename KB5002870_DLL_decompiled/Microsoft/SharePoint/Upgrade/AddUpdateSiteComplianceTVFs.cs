using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.142.2")]
internal class AddUpdateSiteComplianceTVFs : SPContentDatabaseAction
{
	public override string Description => "Add extra TVF to get updated compliance tags.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_SiteComplianceTag_TagUpdated();
}
