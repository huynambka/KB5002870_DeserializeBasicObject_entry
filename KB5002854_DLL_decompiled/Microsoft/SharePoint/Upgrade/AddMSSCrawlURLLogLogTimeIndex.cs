using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.9.0")]
internal class AddMSSCrawlURLLogLogTimeIndex : SPSearchDatabaseAction
{
	public override string Description => "Add IX_MSSCrawlURLLog_LogTime Index";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddMSSCrawlURLLogLogTimeIndex();
}
