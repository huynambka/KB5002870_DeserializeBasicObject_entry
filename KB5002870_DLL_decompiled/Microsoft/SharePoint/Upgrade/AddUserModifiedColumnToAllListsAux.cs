using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.105.0")]
internal class AddUserModifiedColumnToAllListsAux : SPContentDatabaseAction
{
	public override string Description => "Add UserModified timestamp column";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddUserModifiedColumnToAllListsAux();
}
