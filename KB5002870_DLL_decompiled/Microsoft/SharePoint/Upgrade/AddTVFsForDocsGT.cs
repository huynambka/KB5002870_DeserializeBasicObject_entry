using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.21.0")]
internal class AddTVFsForDocsGT : SPContentDatabaseAction
{
	internal const string SchemaVersion = "16.0.21.0";

	public override string Description => "Add TVFs for Docs GT.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.ADDTVF_Docs_PIdGTDocId();
}
