using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.17.0")]
internal class ADDTVF_AllDocs_ParentIdPaged : SPContentDatabaseAction
{
	public override string Description => "ADDTVF_AllDocs_ParentIdPaged";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.ADDTVF_AllDocs_ParentIdPaged();
}
