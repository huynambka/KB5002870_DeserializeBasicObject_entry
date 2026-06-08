using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.10.0")]
internal class AddMSSCrawlQueueDocIDIndex : SPSearchDatabaseAction
{
	public override string Description => "Add IX_MSSCrawlQueue_DocID Index";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddMSSCrawlQueueDocIDIndex();
}
