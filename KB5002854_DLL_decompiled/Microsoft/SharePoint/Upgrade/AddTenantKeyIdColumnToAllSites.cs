using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.123.0")]
internal class AddTenantKeyIdColumnToAllSites : SPContentDatabaseAction
{
	public override string Description => "Adds column to the AllSites table for BYOK. This is the TenantKeyId.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTenantKeyIdColumnToAllSites();
}
