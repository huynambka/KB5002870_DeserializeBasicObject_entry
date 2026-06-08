using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.20.0")]
internal class AddIXMSSCrawlQueueBatchID : SPSearchDatabaseAction
{
	public override string Description => "Add index IX_MSSCrawlQueue_BatchID ";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddMSSCrawlQueueBatchIDDuplicatesIndex();
}
