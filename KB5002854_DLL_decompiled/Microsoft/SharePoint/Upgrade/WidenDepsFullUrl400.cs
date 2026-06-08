using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.25")]
internal class WidenDepsFullUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen Deps FullUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenDepsFullUrl400();
}
