using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.74.0")]
internal class AddTVFStorageMetricsChangesGTSiteIdDocId : SPContentDatabaseAction
{
	public override string Description => "Add AddTVFStorageMetricsChangesGTSiteIdDocId to StorageMetricsChanges table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_StorageMetricsChanges_GT_SiteIdDocId();
}
