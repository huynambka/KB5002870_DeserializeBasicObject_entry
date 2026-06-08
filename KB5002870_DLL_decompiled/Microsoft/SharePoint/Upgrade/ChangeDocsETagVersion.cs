using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.36.0")]
internal class ChangeDocsETagVersion : SPContentDatabaseAction
{
	public override string Description => "Change ETagVersion definition";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.ChangeDocsETagVersion();
}
