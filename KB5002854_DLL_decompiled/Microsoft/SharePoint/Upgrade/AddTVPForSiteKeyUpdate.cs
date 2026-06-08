using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.125.0")]
internal class AddTVPForSiteKeyUpdate : SPContentDatabaseAction
{
	public override string Description => "Adds TVP for updating absinfos for site key change.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTVPForSiteKeyUpdate();
}
