using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.1.0")]
internal class AppManagementAddTVPArrayOfGuids : AppManagementServiceDatabaseAction
{
	public override string Description => "Adding TVP tvpArrayOfGuids";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPAppManagementSqlSchemaUpgradeActions.AddArrayOfGuidsTVP();
}
