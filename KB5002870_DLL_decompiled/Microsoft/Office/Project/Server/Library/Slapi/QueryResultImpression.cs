using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class QueryResultImpression : SPSimpleUsageEvent
{
	internal string ClientType;

	internal string DidYouMean;

	internal bool IsAdvancedSearch;

	internal string ProductVersion;

	internal string Query;

	internal string QueryHash;

	internal string QueryId;

	internal int QueryLocale;

	internal bool QuerySuggested;

	internal string RankingModelId;

	internal string Refiners;

	internal Guid SessionId;

	internal Guid SiteId;

	internal Guid SourceId;

	internal int TriggeredRulesCount;

	internal string UIVersion;

	internal Guid WebId;

	internal string WebTemplate;

	internal int WordsCount;

	internal string PageImpressionId;

	internal string BasePageImpressionId;

	internal DateTime SearchTime;

	internal string ClientFunction;

	internal string ClientFunctionDetails;

	internal Guid TenantId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ClientType", ClientType);
			dictionary.Add("DidYouMean", DidYouMean);
			dictionary.Add("IsAdvancedSearch", IsAdvancedSearch);
			dictionary.Add("ProductVersion", ProductVersion);
			dictionary.Add("Query", Query);
			dictionary.Add("QueryHash", QueryHash);
			dictionary.Add("QueryId", QueryId);
			dictionary.Add("QueryLocale", QueryLocale);
			dictionary.Add("QuerySuggested", QuerySuggested);
			dictionary.Add("RankingModelId", RankingModelId);
			dictionary.Add("Refiners", Refiners);
			dictionary.Add("SessionId", SessionId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SourceId", SourceId);
			dictionary.Add("TriggeredRulesCount", TriggeredRulesCount);
			dictionary.Add("UIVersion", UIVersion);
			dictionary.Add("WebId", WebId);
			dictionary.Add("WebTemplate", WebTemplate);
			dictionary.Add("WordsCount", WordsCount);
			dictionary.Add("PageImpressionId", PageImpressionId);
			dictionary.Add("BasePageImpressionId", BasePageImpressionId);
			dictionary.Add("SearchTime", SearchTime);
			dictionary.Add("ClientFunction", ClientFunction);
			dictionary.Add("ClientFunctionDetails", ClientFunctionDetails);
			dictionary.Add("TenantId", TenantId);
			return dictionary;
		}
	}

	public QueryResultImpression(string pClientType, string pDidYouMean, bool pIsAdvancedSearch, string pProductVersion, string pQuery, string pQueryHash, string pQueryId, int pQueryLocale, bool pQuerySuggested, string pRankingModelId, string pRefiners, Guid pSessionId, Guid pSiteId, Guid pSourceId, int pTriggeredRulesCount, string pUIVersion, Guid pWebId, string pWebTemplate, int pWordsCount, string pPageImpressionId, string pBasePageImpressionId, DateTime pSearchTime, string pClientFunction, string pClientFunctionDetails, Guid pTenantId)
	{
		ClientType = pClientType;
		DidYouMean = pDidYouMean;
		IsAdvancedSearch = pIsAdvancedSearch;
		ProductVersion = pProductVersion;
		Query = pQuery;
		QueryHash = pQueryHash;
		QueryId = pQueryId;
		QueryLocale = pQueryLocale;
		QuerySuggested = pQuerySuggested;
		RankingModelId = pRankingModelId;
		Refiners = pRefiners;
		SessionId = pSessionId;
		SiteId = pSiteId;
		SourceId = pSourceId;
		TriggeredRulesCount = pTriggeredRulesCount;
		UIVersion = pUIVersion;
		WebId = pWebId;
		WebTemplate = pWebTemplate;
		WordsCount = pWordsCount;
		PageImpressionId = pPageImpressionId;
		BasePageImpressionId = pBasePageImpressionId;
		SearchTime = pSearchTime;
		ClientFunction = pClientFunction;
		ClientFunctionDetails = pClientFunctionDetails;
		TenantId = pTenantId;
	}

	internal QueryResultImpression()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("QueryResultImpression", PropertyDictionary);
	}

	public static void WriteLog(string pClientType, string pDidYouMean, bool pIsAdvancedSearch, string pProductVersion, string pQuery, string pQueryHash, string pQueryId, int pQueryLocale, bool pQuerySuggested, string pRankingModelId, string pRefiners, Guid pSessionId, Guid pSiteId, Guid pSourceId, int pTriggeredRulesCount, string pUIVersion, Guid pWebId, string pWebTemplate, int pWordsCount, string pPageImpressionId, string pBasePageImpressionId, DateTime pSearchTime, string pClientFunction, string pClientFunctionDetails, Guid pTenantId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ClientType", pClientType);
		dictionary.Add("DidYouMean", pDidYouMean);
		dictionary.Add("IsAdvancedSearch", pIsAdvancedSearch);
		dictionary.Add("ProductVersion", pProductVersion);
		dictionary.Add("Query", pQuery);
		dictionary.Add("QueryHash", pQueryHash);
		dictionary.Add("QueryId", pQueryId);
		dictionary.Add("QueryLocale", pQueryLocale);
		dictionary.Add("QuerySuggested", pQuerySuggested);
		dictionary.Add("RankingModelId", pRankingModelId);
		dictionary.Add("Refiners", pRefiners);
		dictionary.Add("SessionId", pSessionId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SourceId", pSourceId);
		dictionary.Add("TriggeredRulesCount", pTriggeredRulesCount);
		dictionary.Add("UIVersion", pUIVersion);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("WebTemplate", pWebTemplate);
		dictionary.Add("WordsCount", pWordsCount);
		dictionary.Add("PageImpressionId", pPageImpressionId);
		dictionary.Add("BasePageImpressionId", pBasePageImpressionId);
		dictionary.Add("SearchTime", pSearchTime);
		dictionary.Add("ClientFunction", pClientFunction);
		dictionary.Add("ClientFunctionDetails", pClientFunctionDetails);
		dictionary.Add("TenantId", pTenantId);
		SPSimpleUsageEventLog.WriteLog("QueryResultImpression", dictionary);
	}
}
