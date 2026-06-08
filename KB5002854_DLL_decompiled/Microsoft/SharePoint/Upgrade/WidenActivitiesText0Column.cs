using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.127.0")]
internal class WidenActivitiesText0Column : SPContentDatabaseAction
{
	public override string Description => "Widen Activities Text0 to 400.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenActivitiesText0Column();
}
