using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.0")]
internal class WidenDatabaseInformationName260 : SPContentDatabaseAction
{
	public override string Description => "Widen DatabaseInformation Name to 260 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenDatabaseInformationName260();
}
