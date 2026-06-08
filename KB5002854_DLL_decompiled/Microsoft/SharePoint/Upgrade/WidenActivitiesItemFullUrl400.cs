using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.3")]
internal class WidenActivitiesItemFullUrl400 : SPContentDatabaseAction
{
	public override string Description => "Widen Activities ItemFullUrl to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenActivitiesItemFullUrl400();
}
