using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x0200002E RID: 46
	internal class QueryResultImpression : SPSimpleUsageEvent
	{
		// Token: 0x0600029B RID: 667 RVA: 0x0007351C File Offset: 0x0007171C
		public QueryResultImpression(string pClientType, string pDidYouMean, bool pIsAdvancedSearch, string pProductVersion, string pQuery, string pQueryHash, string pQueryId, int pQueryLocale, bool pQuerySuggested, string pRankingModelId, string pRefiners, Guid pSessionId, Guid pSiteId, Guid pSourceId, int pTriggeredRulesCount, string pUIVersion, Guid pWebId, string pWebTemplate, int pWordsCount, string pPageImpressionId, string pBasePageImpressionId, DateTime pSearchTime, string pClientFunction, string pClientFunctionDetails, Guid pTenantId)
		{
			this.ClientType = pClientType;
			this.DidYouMean = pDidYouMean;
			this.IsAdvancedSearch = pIsAdvancedSearch;
			this.ProductVersion = pProductVersion;
			this.Query = pQuery;
			this.QueryHash = pQueryHash;
			this.QueryId = pQueryId;
			this.QueryLocale = pQueryLocale;
			this.QuerySuggested = pQuerySuggested;
			this.RankingModelId = pRankingModelId;
			this.Refiners = pRefiners;
			this.SessionId = pSessionId;
			this.SiteId = pSiteId;
			this.SourceId = pSourceId;
			this.TriggeredRulesCount = pTriggeredRulesCount;
			this.UIVersion = pUIVersion;
			this.WebId = pWebId;
			this.WebTemplate = pWebTemplate;
			this.WordsCount = pWordsCount;
			this.PageImpressionId = pPageImpressionId;
			this.BasePageImpressionId = pBasePageImpressionId;
			this.SearchTime = pSearchTime;
			this.ClientFunction = pClientFunction;
			this.ClientFunctionDetails = pClientFunctionDetails;
			this.TenantId = pTenantId;
		}

		// Token: 0x0600029C RID: 668 RVA: 0x000735F4 File Offset: 0x000717F4
		internal QueryResultImpression()
		{
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600029D RID: 669 RVA: 0x000735FC File Offset: 0x000717FC
		internal Dictionary<string, object> PropertyDictionary
		{
			get
			{
				return new Dictionary<string, object>
				{
					{ "ClientType", this.ClientType },
					{ "DidYouMean", this.DidYouMean },
					{ "IsAdvancedSearch", this.IsAdvancedSearch },
					{ "ProductVersion", this.ProductVersion },
					{ "Query", this.Query },
					{ "QueryHash", this.QueryHash },
					{ "QueryId", this.QueryId },
					{ "QueryLocale", this.QueryLocale },
					{ "QuerySuggested", this.QuerySuggested },
					{ "RankingModelId", this.RankingModelId },
					{ "Refiners", this.Refiners },
					{ "SessionId", this.SessionId },
					{ "SiteId", this.SiteId },
					{ "SourceId", this.SourceId },
					{ "TriggeredRulesCount", this.TriggeredRulesCount },
					{ "UIVersion", this.UIVersion },
					{ "WebId", this.WebId },
					{ "WebTemplate", this.WebTemplate },
					{ "WordsCount", this.WordsCount },
					{ "PageImpressionId", this.PageImpressionId },
					{ "BasePageImpressionId", this.BasePageImpressionId },
					{ "SearchTime", this.SearchTime },
					{ "ClientFunction", this.ClientFunction },
					{ "ClientFunctionDetails", this.ClientFunctionDetails },
					{ "TenantId", this.TenantId }
				};
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x000737F0 File Offset: 0x000719F0
		public override void WriteLog()
		{
			SPSimpleUsageEventLog.WriteLog("QueryResultImpression", this.PropertyDictionary);
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00073804 File Offset: 0x00071A04
		public static void WriteLog(string pClientType, string pDidYouMean, bool pIsAdvancedSearch, string pProductVersion, string pQuery, string pQueryHash, string pQueryId, int pQueryLocale, bool pQuerySuggested, string pRankingModelId, string pRefiners, Guid pSessionId, Guid pSiteId, Guid pSourceId, int pTriggeredRulesCount, string pUIVersion, Guid pWebId, string pWebTemplate, int pWordsCount, string pPageImpressionId, string pBasePageImpressionId, DateTime pSearchTime, string pClientFunction, string pClientFunctionDetails, Guid pTenantId)
		{
			SPSimpleUsageEventLog.WriteLog("QueryResultImpression", new Dictionary<string, object>
			{
				{ "ClientType", pClientType },
				{ "DidYouMean", pDidYouMean },
				{ "IsAdvancedSearch", pIsAdvancedSearch },
				{ "ProductVersion", pProductVersion },
				{ "Query", pQuery },
				{ "QueryHash", pQueryHash },
				{ "QueryId", pQueryId },
				{ "QueryLocale", pQueryLocale },
				{ "QuerySuggested", pQuerySuggested },
				{ "RankingModelId", pRankingModelId },
				{ "Refiners", pRefiners },
				{ "SessionId", pSessionId },
				{ "SiteId", pSiteId },
				{ "SourceId", pSourceId },
				{ "TriggeredRulesCount", pTriggeredRulesCount },
				{ "UIVersion", pUIVersion },
				{ "WebId", pWebId },
				{ "WebTemplate", pWebTemplate },
				{ "WordsCount", pWordsCount },
				{ "PageImpressionId", pPageImpressionId },
				{ "BasePageImpressionId", pBasePageImpressionId },
				{ "SearchTime", pSearchTime },
				{ "ClientFunction", pClientFunction },
				{ "ClientFunctionDetails", pClientFunctionDetails },
				{ "TenantId", pTenantId }
			});
		}

		// Token: 0x0400006C RID: 108
		internal string ClientType;

		// Token: 0x0400006D RID: 109
		internal string DidYouMean;

		// Token: 0x0400006E RID: 110
		internal bool IsAdvancedSearch;

		// Token: 0x0400006F RID: 111
		internal string ProductVersion;

		// Token: 0x04000070 RID: 112
		internal string Query;

		// Token: 0x04000071 RID: 113
		internal string QueryHash;

		// Token: 0x04000072 RID: 114
		internal string QueryId;

		// Token: 0x04000073 RID: 115
		internal int QueryLocale;

		// Token: 0x04000074 RID: 116
		internal bool QuerySuggested;

		// Token: 0x04000075 RID: 117
		internal string RankingModelId;

		// Token: 0x04000076 RID: 118
		internal string Refiners;

		// Token: 0x04000077 RID: 119
		internal Guid SessionId;

		// Token: 0x04000078 RID: 120
		internal Guid SiteId;

		// Token: 0x04000079 RID: 121
		internal Guid SourceId;

		// Token: 0x0400007A RID: 122
		internal int TriggeredRulesCount;

		// Token: 0x0400007B RID: 123
		internal string UIVersion;

		// Token: 0x0400007C RID: 124
		internal Guid WebId;

		// Token: 0x0400007D RID: 125
		internal string WebTemplate;

		// Token: 0x0400007E RID: 126
		internal int WordsCount;

		// Token: 0x0400007F RID: 127
		internal string PageImpressionId;

		// Token: 0x04000080 RID: 128
		internal string BasePageImpressionId;

		// Token: 0x04000081 RID: 129
		internal DateTime SearchTime;

		// Token: 0x04000082 RID: 130
		internal string ClientFunction;

		// Token: 0x04000083 RID: 131
		internal string ClientFunctionDetails;

		// Token: 0x04000084 RID: 132
		internal Guid TenantId;
	}
}
