using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.14")]
internal class WidenAllWebsCustomMasterUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllWebs CustomMasterUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllWebsCustomMasterUrl400();
}
