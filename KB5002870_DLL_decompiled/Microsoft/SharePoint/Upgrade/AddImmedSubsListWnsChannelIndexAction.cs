using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.81.0")]
internal class AddImmedSubsListWnsChannelIndexAction : SPContentDatabaseAction
{
	public override string Description => "Adds ImmedSubscriptions_SiteIdListIdWnsChannel index and TVF that uses it.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddImmedSubsListWnsChannelIndex();
}
