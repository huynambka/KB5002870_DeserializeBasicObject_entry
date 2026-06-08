using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.41.0")]
internal class AdddTVFDocsIdGT : SPContentDatabaseAction
{
	public override string Description => "Add  TVF_DocsIdGT";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.ADDTVFDocsIdGT();
}
