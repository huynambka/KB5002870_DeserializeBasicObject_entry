using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.83.0")]
internal class AddGroupsPagingTVFsAction : SPContentDatabaseAction
{
	public override string Description => "Add groups paging TVFs.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddGroupsPagingTVFs();
}
