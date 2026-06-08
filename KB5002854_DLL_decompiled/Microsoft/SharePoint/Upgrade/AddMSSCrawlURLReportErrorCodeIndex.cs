using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.2.0")]
internal class AddMSSCrawlURLReportErrorCodeIndex : SPSearchDatabaseAction
{
	public override string Description => "Add IX_MSSCrawlURLReport_ErrorCode Index";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReportErrorCodeIndex();
}
