using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.11.0")]
internal class ResizeObjectIDColMSSCrawlUrl : SPSearchDatabaseAction
{
	public override string Description => "Resize ObjectID column to 125 chars";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.ResizeObjectIDColMSSCrawlUrl();
}
