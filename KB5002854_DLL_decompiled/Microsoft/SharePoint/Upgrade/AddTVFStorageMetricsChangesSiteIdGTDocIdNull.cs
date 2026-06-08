using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.75.0")]
internal class AddTVFStorageMetricsChangesSiteIdGTDocIdNull : SPContentDatabaseAction
{
	public override string Description => "Add AddTVFStorageMetricsChangesSiteIdGTDocIdNull to StorageMetricsChanges table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVF_StorageMetricsChanges_SiteIdGTDocIdNull();
}
