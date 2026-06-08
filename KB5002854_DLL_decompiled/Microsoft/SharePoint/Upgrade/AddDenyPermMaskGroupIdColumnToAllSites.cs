using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.31.0")]
internal class AddDenyPermMaskGroupIdColumnToAllSites : SPContentDatabaseAction
{
	public override string Description => "Add DenyPermMaskGroupId Column To AllSites.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddDenyPermMaskGroupIdColumnToAllSites();
}
