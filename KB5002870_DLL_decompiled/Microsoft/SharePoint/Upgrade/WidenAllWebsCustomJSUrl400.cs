using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.13")]
internal class WidenAllWebsCustomJSUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllWebs CustomJSUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllWebsCustomJSUrl400();
}
