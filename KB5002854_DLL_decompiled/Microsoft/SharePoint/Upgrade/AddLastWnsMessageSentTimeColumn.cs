using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.94.0")]
internal class AddLastWnsMessageSentTimeColumn : SPContentDatabaseAction
{
	public override string Description => "Add LastWnsMessageSentTime column to ImmedSubscriptions table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddLastWnsMessageSentTimeColumn();
}
