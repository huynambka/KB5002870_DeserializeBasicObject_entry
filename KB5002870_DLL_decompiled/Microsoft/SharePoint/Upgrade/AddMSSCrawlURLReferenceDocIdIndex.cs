using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.4.0")]
internal class AddMSSCrawlURLReferenceDocIdIndex : SPSearchDatabaseAction
{
	public override string Description => "Add IX_MSSCrawlURL_ReferenceDocID Index";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddMSSCrawlURLReferenceDocIdIndex();
}
