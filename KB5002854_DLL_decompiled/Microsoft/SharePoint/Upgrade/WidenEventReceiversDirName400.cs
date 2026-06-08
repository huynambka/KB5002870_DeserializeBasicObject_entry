using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.27")]
internal class WidenEventReceiversDirName400 : SPContentDatabaseAction
{
	public override string Description => "Widen EventReceivers DirName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenEventReceiversDirName400();
}
