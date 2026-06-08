using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.7.0")]
internal class AddMSSCrawlURLReportTimeStampIsDeletedIndex : SPSearchDatabaseAction
{
	public override string Description => "Add IX_MSSCrawlURLReport_TimeStamp_IsDeleted Index";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReportTimeStampIsDeletedIndex();
}
