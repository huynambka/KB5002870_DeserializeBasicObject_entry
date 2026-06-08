using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.37.0")]
internal class ChangeDocsEffectiveVersion : SPContentDatabaseAction
{
	public override string Description => "Change EffectiveVersion definition";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.ChangeDocsEffectiveVersion();
}
