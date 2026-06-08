using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.3.0")]
internal class AddReferenceDocIDColumn : SPSearchDatabaseAction
{
	public override string Description => "Add ReferenceDocID column";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddReferenceDocIDColumn();
}
