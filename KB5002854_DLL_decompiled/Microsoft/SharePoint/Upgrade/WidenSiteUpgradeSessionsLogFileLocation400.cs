using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.37")]
internal class WidenSiteUpgradeSessionsLogFileLocation400 : SPContentDatabaseAction
{
	public override string Description => "Widen SiteUpgradeSessions LogFileLocation to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenSiteUpgradeSessionsLogFileLocation400();
}
