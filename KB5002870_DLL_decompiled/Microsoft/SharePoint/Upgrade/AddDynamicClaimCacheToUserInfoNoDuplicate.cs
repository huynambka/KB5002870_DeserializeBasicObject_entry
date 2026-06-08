using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.45.0")]
internal class AddDynamicClaimCacheToUserInfoNoDuplicate : SPContentDatabaseAction
{
	public override string Description => "Add columns to the UserInfo table to support caching a principal's dynamic claims.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDynamicClaimCacheToUserInfo();
}
