using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.3.1")]
internal class UpdateTVFLockHintsForSiteSubscriptionNotNull : SPContentDatabaseAction
{
	public override string Description => "Update TVF LockHints for Sites_SubscriptionIdNotNull.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateTVF_Sites_SubscriptionIdNotNull();
}
