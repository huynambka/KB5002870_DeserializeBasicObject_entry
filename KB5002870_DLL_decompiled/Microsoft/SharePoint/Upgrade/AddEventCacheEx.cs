using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.5.0")]
internal class AddEventCacheEx : SPContentDatabaseAction
{
	internal const string SchemaVersion = "16.0.5.0";

	public override string Description => "Add EventCacheEx table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddEventCacheExTable();
}
