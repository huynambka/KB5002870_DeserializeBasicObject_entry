using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.8")]
internal class WidenAllLinksTargetDirName400 : SPContentDatabaseAction
{
	public override string Description => "Widen AllLinks TargetDirName to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenAllLinksTargetDirName400();
}
