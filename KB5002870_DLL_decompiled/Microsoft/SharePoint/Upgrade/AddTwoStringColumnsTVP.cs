using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.42.0")]
internal class AddTwoStringColumnsTVP : SPContentDatabaseAction
{
	public override string Description => "Add TVP with two string columns.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddTwoStringColumnsTVP();
}
