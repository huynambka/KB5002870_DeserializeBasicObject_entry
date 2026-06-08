using System;
using System.Data;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.SearchCore.Admin;
using Microsoft.Ceres.SearchCore.TenantMapping;
using Microsoft.Ceres.SearchCore.TenantMapping.Crawl;
using Microsoft.Office.Server.Search.Administration;

namespace Microsoft.Office.Server.Search.TenantMapping.TenantMove;

internal class SharepointTenantCrawler : ITenantCrawler
{
	private DataTable crawlHistory;

	private ITenantCrawlStatisticsGenerator statisticsGenerator;

	private ITopologyConfiguration config;

	private IClock clock;

	public SharepointTenantCrawler(IClock clock, DataTable crawlHistory, ITenantCrawlStatisticsGenerator statisticsGenerator, ITopologyConfiguration config)
	{
		this.statisticsGenerator = statisticsGenerator;
		this.crawlHistory = crawlHistory;
		this.clock = clock;
		this.config = config;
	}

	public void RecrawlTenant(Guid tenantId)
	{
	}

	public SearchTenantInfo GetCrawlStateFromStatistics(SearchTenantInfo tenant)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Expected O, but got Unknown
		TenantCrawlStatistics val = statisticsGenerator.GenerateCrawlStatistics(tenant.TenantId, tenant.CrawlStartedTimestamp);
		SearchTenantInfo val2 = new SearchTenantInfo(tenant);
		val2.TimeStamp = clock.UtcNow;
		SearchTenantInfo val3 = val2;
		if (val.DocumentsCrawledOk + val.DocumentsFailedCrawling >= val.TotalDocumentsStored && val.DocumentsCrawledOk * 100 / val.TotalDocumentsStored >= config.PercentageCrawledForMoveSuccess)
		{
			val3.State = (TenantMappingState)300;
		}
		return val3;
	}

	public SearchTenantInfo GetCrawlState(SearchTenantInfo tenant)
	{
		foreach (object row in crawlHistory.Rows)
		{
			DataRow dataRow = (DataRow)row;
			DateTime dateTime = (DateTime)dataRow[CrawlLog.Strings.CrawlEndTime];
			if (dateTime != DateTime.MaxValue && dateTime > tenant.TimeStamp)
			{
				return GetCrawlStateFromStatistics(tenant);
			}
		}
		return tenant;
	}
}
