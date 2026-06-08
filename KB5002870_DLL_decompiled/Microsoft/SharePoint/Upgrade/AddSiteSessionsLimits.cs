using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.140.0")]
internal class AddSiteSessionsLimits : SPContentDatabaseAction
{
	public override string Description => "Add SiteSessions limits.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSiteSessionsLimits();
}
