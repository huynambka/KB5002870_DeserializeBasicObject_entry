using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.115.0")]
internal class AddWebDesignPackageId : SPContentDatabaseAction
{
	public override string Description => "Add DesignPackageId column to AllWebs table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddWebDesignPackageId();
}
