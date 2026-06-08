using Microsoft.SharePoint.Utilities.Sql;

namespace Microsoft.SharePoint.Upgrade;

[TargetSchemaVersion("16.0.5.0")]
internal class AddTVFMSSCrawlURLReferenceDocID : SPSearchDatabaseAction
{
	public override string Description => "Add TVF_MSSCrawlURL_ReferenceDocID TVF";

	protected override ISchemaUpgradeAction SchemaUpgradeActionDelegate => SPSearchDatabaseUpgradeActions.AddTVFMSSCrawlURLReferenceDocID();
}
