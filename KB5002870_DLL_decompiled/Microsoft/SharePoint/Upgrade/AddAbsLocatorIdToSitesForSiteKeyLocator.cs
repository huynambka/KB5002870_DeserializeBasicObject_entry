using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.141.0")]
internal class AddAbsLocatorIdToSitesForSiteKeyLocator : SPContentDatabaseAction
{
	public override string Description => "Add AbsLocatorId to AllSites table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddAbsLocatorIdToSitesForSiteKeyLocator();
}
