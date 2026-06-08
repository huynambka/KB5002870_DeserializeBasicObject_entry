using System.Globalization;
using Microsoft.Search.Upgrade;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("15.0.7.0")]
internal class SourceDocIDIndexOnCrawlLinks : SearchGathererDatabaseAction
{
	public override string Description => "SourceDocID Index On CrawlLinks";

	public override void Upgrade()
	{
		((SPAction)this).Log.DebugTag(2474254u, string.Format(CultureInfo.InvariantCulture, "SourceDocIDIndexOnCrawlLinks on database '{0}'.", new object[1] { base.DatabaseSequence.SearchDatabase.FullName }));
		((SPDatabaseAction)this).ExecuteSql(SearchGathererSqlScripts.SourceDocIDIndexOnCrawlLinks);
	}
}
