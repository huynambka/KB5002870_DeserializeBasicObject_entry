using System;
using Microsoft.Ceres.SearchCore.TenantMapping.Crawl;

namespace Microsoft.Office.Server.Search.TenantMapping.TenantMove;

internal class SharepointTenantStatisticsGenerator : ITenantCrawlStatisticsGenerator
{
	public TenantCrawlStatistics GenerateCrawlStatistics(Guid tenantId, DateTime startTime)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		TenantCrawlStatistics val = new TenantCrawlStatistics();
		val.DocumentsCrawledOk = 0;
		val.DocumentsFailedCrawling = 0;
		val.TotalDocumentsStored = 100;
		return val;
	}
}
