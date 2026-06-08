using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.52.0")]
internal class SplitMSSBestBetResultsUrl : SearchAdminDatabaseAction
{
	public override string Description => "Split MSSBestBetResults.Url column into two because existing index prevents using its full size";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2455635u, string.Format(CultureInfo.InvariantCulture, "SplitMSSBestBetResultsUrl in database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(QueryPipelineSqlScripts.SplitMSSBestBetResultsUrl);
	}
}
