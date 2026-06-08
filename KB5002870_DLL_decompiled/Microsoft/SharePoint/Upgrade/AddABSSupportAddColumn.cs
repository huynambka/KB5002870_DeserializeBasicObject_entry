using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.23.0")]
internal class AddABSSupportAddColumn : SPContentDatabaseAction
{
	public override string Description => "Add ABS support for Docstreams table, Add Column. ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddABSSupportForDocStreamsAddColumn();
}
