using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.12")]
internal class WidenAllWebsAlternateHeaderUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllWebs AlternateHeaderUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllWebsAlternateHeaderUrl400();
}
