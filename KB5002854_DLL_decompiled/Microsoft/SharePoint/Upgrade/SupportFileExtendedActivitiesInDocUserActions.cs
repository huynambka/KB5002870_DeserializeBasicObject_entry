using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.148.0")]
internal class SupportFileExtendedActivitiesInDocUserActions : SPContentDatabaseAction
{
	public override string Description => "Add TVF, Index, and Sproc in Activities and DocUserActions to support file extended activities";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.SupportFileExtendedActivitiesInDocUserActions();
}
