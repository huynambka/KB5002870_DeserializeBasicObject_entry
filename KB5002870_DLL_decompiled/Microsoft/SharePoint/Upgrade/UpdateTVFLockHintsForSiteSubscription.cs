using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.3.0")]
internal class UpdateTVFLockHintsForSiteSubscription : SPContentDatabaseAction
{
	public override string Description => "Update TVF LockHints for Sites_SubscriptionId.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.UpdateTVF_Sites_SubscriptionId();
}
