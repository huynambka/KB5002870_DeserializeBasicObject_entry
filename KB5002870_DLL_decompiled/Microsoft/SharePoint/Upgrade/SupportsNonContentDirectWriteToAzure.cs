using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.65.0")]
internal class SupportsNonContentDirectWriteToAzure : SPContentDatabaseAction
{
	public override string Description => "Add TVP for non content direct write to ABS";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDirectWriteToAzureStreamData();
}
