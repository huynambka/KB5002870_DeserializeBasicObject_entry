using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.4.0")]
internal class AddDocsHashColumn : SPContentDatabaseAction
{
	public override string Description => "Add Docs Hash column.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDocsHash();
}
