using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.24.0")]
internal class AddABSSupportAddIndex : SPContentDatabaseAction
{
	public override string Description => "Add ABS support for Docstreams table, Add Index. ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddABSSupportForDocStreamsAddIndex();
}
