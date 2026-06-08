using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion(BreaksSerialization = false, Schema = "16.0.111.0")]
internal class CreateWebArrayTvpForAllWebs : SPContentDatabaseAction
{
	public override string Description => "Add array of WebIds / SiteIds to AllWebs that can be used in stored procs.";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSqlSchemaUpgradeActions.CreateWebArrayTvpForAllWebs();
}
