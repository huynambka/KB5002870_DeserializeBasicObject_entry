using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.24")]
internal class WidenDepsDepDesc400 : SPContentDatabaseAction
{
	public override string Description => "Widen Deps DepDesc to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenDepsDepDesc400();
}
