using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.28")]
internal class WidenEventReceiversLeafName400 : SPContentDatabaseAction
{
	public override string Description => "Widen EventReceivers LeafName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenEventReceiversLeafName400();
}
