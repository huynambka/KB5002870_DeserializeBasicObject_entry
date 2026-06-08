using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.22.0")]
internal class UpdateAppDatabaseMetadataTable_AddLastAccessedDateStorageStateCols : SPContentDatabaseAction
{
	public override string Description => "Add LastAccessedDate and StorageState columns to AppDatabaseMetadata table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLastAccessedDateStorageStateCols();
}
