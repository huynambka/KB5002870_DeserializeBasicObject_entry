using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.151.0")]
internal class AddSupportForActivitiesImportExportAction : SPContentDatabaseAction
{
	public override string Description => "Add support for Import/Export activities.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddSupportForActivitiesImportExport();
}
