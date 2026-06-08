using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.118.0")]
internal class AddRedirectUrlColumnToAllSites : SPContentDatabaseAction
{
	public override string Description => "Add RedirectUrl to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddRedirectUrlColumnToAllSites();
}
