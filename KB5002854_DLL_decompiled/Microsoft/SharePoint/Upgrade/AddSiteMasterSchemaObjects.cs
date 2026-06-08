using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.7.0")]
internal class AddSiteMasterSchemaObjects : SPContentDatabaseAction
{
	public override string Description => "Add SiteMasters schema objects.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSiteMastersTable();
}
