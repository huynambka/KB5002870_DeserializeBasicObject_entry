using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.38.0")]
internal class AddSubSettingsCacheColumnsToAllSites : SPContentDatabaseAction
{
	public override string Description => "Add subscription settings cache columns";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSubSettingsCacheColumnsToAllSites();
}
