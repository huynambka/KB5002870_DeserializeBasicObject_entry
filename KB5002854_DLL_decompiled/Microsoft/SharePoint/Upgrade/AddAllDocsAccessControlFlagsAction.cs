using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.110.0")]
internal class AddAllDocsAccessControlFlagsAction : SPContentDatabaseAction
{
	public override string Description => "Add AccessControlFlags column to AllDocs table.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.AddAllDocsAccessControlFlagsColumn();
}
