using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.112.38")]
internal class WidenSolutionsName400 : SPContentDatabaseAction
{
	public override string Description => "Widen Solutions Name to support 400 characters.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.WidenSolutionsName400();
}
