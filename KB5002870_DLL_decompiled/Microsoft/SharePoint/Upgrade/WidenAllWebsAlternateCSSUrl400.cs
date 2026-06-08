using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.11")]
internal class WidenAllWebsAlternateCSSUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllWebs AlternateCSSUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllWebsAlternateCSSUrl400();
}
