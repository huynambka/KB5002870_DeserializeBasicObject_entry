using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.12.0")]
internal class AddTVFsForStorageMetricsSProcs : SPContentDatabaseAction
{
	public override string Description => "Add TVFs for storage metrics sprocs.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_AllWebParts_SiteIsCur();
}
