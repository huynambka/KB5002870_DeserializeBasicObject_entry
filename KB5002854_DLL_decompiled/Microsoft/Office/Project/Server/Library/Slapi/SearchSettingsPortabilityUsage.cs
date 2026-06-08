using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SearchSettingsPortabilityUsage : SPSimpleUsageEvent
{
	internal bool IsExport;

	internal string ProductVersion;

	internal Guid WebId;

	internal string WebTemplate;

	internal Guid SiteId;

	internal bool DefaultSourceIsChanged;

	internal bool QueryRulesIsChanged;

	internal bool SearchSourcesIsChanged;

	internal bool RankingModelIsChanged;

	internal bool ResultTypesIsChanged;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("IsExport", IsExport);
			dictionary.Add("ProductVersion", ProductVersion);
			dictionary.Add("WebId", WebId);
			dictionary.Add("WebTemplate", WebTemplate);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("DefaultSourceIsChanged", DefaultSourceIsChanged);
			dictionary.Add("QueryRulesIsChanged", QueryRulesIsChanged);
			dictionary.Add("SearchSourcesIsChanged", SearchSourcesIsChanged);
			dictionary.Add("RankingModelIsChanged", RankingModelIsChanged);
			dictionary.Add("ResultTypesIsChanged", ResultTypesIsChanged);
			return dictionary;
		}
	}

	public SearchSettingsPortabilityUsage(bool pIsExport, string pProductVersion, Guid pWebId, string pWebTemplate, Guid pSiteId, bool pDefaultSourceIsChanged, bool pQueryRulesIsChanged, bool pSearchSourcesIsChanged, bool pRankingModelIsChanged, bool pResultTypesIsChanged)
	{
		IsExport = pIsExport;
		ProductVersion = pProductVersion;
		WebId = pWebId;
		WebTemplate = pWebTemplate;
		SiteId = pSiteId;
		DefaultSourceIsChanged = pDefaultSourceIsChanged;
		QueryRulesIsChanged = pQueryRulesIsChanged;
		SearchSourcesIsChanged = pSearchSourcesIsChanged;
		RankingModelIsChanged = pRankingModelIsChanged;
		ResultTypesIsChanged = pResultTypesIsChanged;
	}

	internal SearchSettingsPortabilityUsage()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SearchSettingsPortabilityUsage", PropertyDictionary);
	}

	public static void WriteLog(bool pIsExport, string pProductVersion, Guid pWebId, string pWebTemplate, Guid pSiteId, bool pDefaultSourceIsChanged, bool pQueryRulesIsChanged, bool pSearchSourcesIsChanged, bool pRankingModelIsChanged, bool pResultTypesIsChanged)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("IsExport", pIsExport);
		dictionary.Add("ProductVersion", pProductVersion);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("WebTemplate", pWebTemplate);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("DefaultSourceIsChanged", pDefaultSourceIsChanged);
		dictionary.Add("QueryRulesIsChanged", pQueryRulesIsChanged);
		dictionary.Add("SearchSourcesIsChanged", pSearchSourcesIsChanged);
		dictionary.Add("RankingModelIsChanged", pRankingModelIsChanged);
		dictionary.Add("ResultTypesIsChanged", pResultTypesIsChanged);
		SPSimpleUsageEventLog.WriteLog("SearchSettingsPortabilityUsage", dictionary);
	}
}
