using Microsoft.Office.Server.Search.Administration;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Upgrade;

namespace Microsoft.Office.Server.Search.Upgrade;

[TargetSchemaVersion("14.0.5.0")]
internal sealed class EnsureSearchServiceCrawlLogTimerJobs : EnsureSearchDatabaseActionBase
{
	public override void Upgrade()
	{
		SearchServiceApplication searchApplication = base.SearchApplication;
		((SPAction)this).Log.DebugTag(2474270u, "Registering Crawl Report Cleanup JobDefinition for search services application '{0}'.", new object[1] { ((SPPersistedObject)searchApplication).Name });
		CrawlReportCleanupJobDefinition.EnsureJob(searchApplication);
	}
}
