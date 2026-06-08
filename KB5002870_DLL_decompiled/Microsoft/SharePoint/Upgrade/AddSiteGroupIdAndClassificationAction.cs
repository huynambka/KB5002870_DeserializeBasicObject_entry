using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.101.0")]
internal class AddSiteGroupIdAndClassificationAction : SPContentDatabaseAction
{
	public override string Description => "Add GroupId and SiteClassification columns to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddAllSitesGroupIdAndClassificationColumns();
}
