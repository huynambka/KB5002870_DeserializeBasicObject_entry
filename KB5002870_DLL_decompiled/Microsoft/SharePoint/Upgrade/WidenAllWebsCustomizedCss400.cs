using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.15")]
internal class WidenAllWebsCustomizedCss400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllWebs CustomizedCss to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllWebsCustomizedCss400();
}
