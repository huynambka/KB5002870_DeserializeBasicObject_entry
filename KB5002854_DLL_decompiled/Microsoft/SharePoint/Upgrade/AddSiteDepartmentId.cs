using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.133.0")]
internal class AddSiteDepartmentId : SPContentDatabaseAction
{
	public override string Description => "Adds DepartmentId column to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSiteDepartmentId();
}
