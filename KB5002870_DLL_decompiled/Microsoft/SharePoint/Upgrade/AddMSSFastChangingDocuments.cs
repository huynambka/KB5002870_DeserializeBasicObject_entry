using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.25.0")]
internal class AddMSSFastChangingDocuments : SPSearchDatabaseAction
{
	public override string Description => "Add AddMSSFastChangingDocuments table ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddMssFastChangingDocumentsTable();
}
