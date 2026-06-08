using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.26")]
internal class WidenEventCacheItemFullUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen EventCache ItemFullUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenEventCacheItemFullUrl400();
}
