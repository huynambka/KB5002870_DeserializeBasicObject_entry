using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SearchResultItemType : SPSimpleUsageEvent
{
	internal Guid ResultItemTypeId;

	internal string Action;

	internal string ResultItemTypeName;

	internal Guid WebId;

	internal Guid SiteId;

	internal string Rules;

	internal int RulePriority;

	internal string DisplayProperties;

	internal string DisplayTemplateUrl;

	internal Guid SourceId;

	internal bool OptimizeForFrequentUse;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("ResultItemTypeId", ResultItemTypeId);
			dictionary.Add("Action", Action);
			dictionary.Add("ResultItemTypeName", ResultItemTypeName);
			dictionary.Add("WebId", WebId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("Rules", Rules);
			dictionary.Add("RulePriority", RulePriority);
			dictionary.Add("DisplayProperties", DisplayProperties);
			dictionary.Add("DisplayTemplateUrl", DisplayTemplateUrl);
			dictionary.Add("SourceId", SourceId);
			dictionary.Add("OptimizeForFrequentUse", OptimizeForFrequentUse);
			return dictionary;
		}
	}

	public SearchResultItemType(Guid pResultItemTypeId, string pAction, string pResultItemTypeName, Guid pWebId, Guid pSiteId, string pRules, int pRulePriority, string pDisplayProperties, string pDisplayTemplateUrl, Guid pSourceId, bool pOptimizeForFrequentUse)
	{
		ResultItemTypeId = pResultItemTypeId;
		Action = pAction;
		ResultItemTypeName = pResultItemTypeName;
		WebId = pWebId;
		SiteId = pSiteId;
		Rules = pRules;
		RulePriority = pRulePriority;
		DisplayProperties = pDisplayProperties;
		DisplayTemplateUrl = pDisplayTemplateUrl;
		SourceId = pSourceId;
		OptimizeForFrequentUse = pOptimizeForFrequentUse;
	}

	internal SearchResultItemType()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SearchResultItemType", PropertyDictionary);
	}

	public static void WriteLog(Guid pResultItemTypeId, string pAction, string pResultItemTypeName, Guid pWebId, Guid pSiteId, string pRules, int pRulePriority, string pDisplayProperties, string pDisplayTemplateUrl, Guid pSourceId, bool pOptimizeForFrequentUse)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("ResultItemTypeId", pResultItemTypeId);
		dictionary.Add("Action", pAction);
		dictionary.Add("ResultItemTypeName", pResultItemTypeName);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("Rules", pRules);
		dictionary.Add("RulePriority", pRulePriority);
		dictionary.Add("DisplayProperties", pDisplayProperties);
		dictionary.Add("DisplayTemplateUrl", pDisplayTemplateUrl);
		dictionary.Add("SourceId", pSourceId);
		dictionary.Add("OptimizeForFrequentUse", pOptimizeForFrequentUse);
		SPSimpleUsageEventLog.WriteLog("SearchResultItemType", dictionary);
	}
}
