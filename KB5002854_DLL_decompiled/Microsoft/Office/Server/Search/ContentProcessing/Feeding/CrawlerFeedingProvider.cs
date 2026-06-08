using System;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Office.Server.Search.ContentProcessing.Feeding;

internal class CrawlerFeedingProvider : IFeedingProvider
{
	private readonly IRecrawlProvider spRecrawlProvider;

	private readonly int timeBetweenRequest = 10;

	private DateTime firstRequest = DateTime.UtcNow;

	private int numFeeds;

	private int smallTenantSize = 100;

	public string Name => "SharePointCrawler";

	public int Id => 0;

	public CrawlerFeedingProvider(IRecrawlProvider spRecrawlProvider)
	{
		this.spRecrawlProvider = spRecrawlProvider;
	}

	public FeedingProviderStatus FeedTenant(Guid tenantId)
	{
		DateTime utcNow = DateTime.UtcNow;
		RecrawlProgress recrawlProgress = spRecrawlProvider.GetRecrawlProgress(tenantId, utcNow);
		spRecrawlProvider.RecrawlTenant(tenantId);
		ULS.SendTraceTag(5022912u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Crawler feeding provider requested re-feed of tenant {0}", new object[1] { tenantId });
		return new FeedingProviderStatus(this, (int)recrawlProgress.TotalCount, 0, 0, tenantId, DateTime.UtcNow, 0, isDone: false);
	}

	public FeedingProviderStatus GetFeedingProviderStatus(Guid tenantId, DateTime sinceDate, int tenantSize)
	{
		if ((sinceDate - firstRequest).Duration().TotalMinutes > (double)timeBetweenRequest)
		{
			numFeeds = spRecrawlProvider.GetFeedsSince(sinceDate);
			firstRequest = sinceDate;
		}
		bool isDone;
		if (tenantSize < smallTenantSize)
		{
			isDone = numFeeds > 1;
			ULS.SendTraceTag(5871306u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Crawler feeding provider not getting recrawl progress on tenant {0} with size {1}", new object[2] { tenantId, tenantSize });
			return new FeedingProviderStatus(this, tenantSize, 0, 0, tenantId, DateTime.UtcNow, (short)numFeeds, isDone);
		}
		RecrawlProgress recrawlProgress = spRecrawlProvider.GetRecrawlProgress(tenantId, sinceDate);
		isDone = numFeeds > 5 || ((double)recrawlProgress.Failures + (double)recrawlProgress.Successes) / (double)recrawlProgress.TotalCount > 0.95;
		return new FeedingProviderStatus(this, (int)recrawlProgress.TotalCount, (int)recrawlProgress.Successes, (int)recrawlProgress.Failures, tenantId, DateTime.UtcNow, (short)numFeeds, isDone);
	}
}
