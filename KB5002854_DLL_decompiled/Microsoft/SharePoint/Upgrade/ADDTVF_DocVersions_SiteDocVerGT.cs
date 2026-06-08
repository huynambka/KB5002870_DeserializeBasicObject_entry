using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.19.0")]
internal class ADDTVF_DocVersions_SiteDocVerGT : SPContentDatabaseAction
{
	public override string Description => "ADDTVF_DocVersions_SiteDocVerGT";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.ADDTVF_DocVersions_SiteDocVerGT();
}
