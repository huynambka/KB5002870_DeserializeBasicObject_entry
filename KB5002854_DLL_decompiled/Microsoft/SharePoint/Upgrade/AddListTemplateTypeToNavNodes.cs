using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.116.0")]
internal class AddListTemplateTypeToNavNodes : SPContentDatabaseAction
{
	public override string Description => "Add ListTemplateType column to NavNodes table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddListTemplateTypeToNavNodes();
}
