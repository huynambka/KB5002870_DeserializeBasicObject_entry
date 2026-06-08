using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ScheduledInsightsQueryLog : SPSimpleUsageEvent
{
	internal Guid TenantId;

	internal string QueryName;

	internal string SiteGroup;

	internal int Count;

	internal long Size;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("QueryName", QueryName);
			dictionary.Add("SiteGroup", SiteGroup);
			dictionary.Add("Count", Count);
			dictionary.Add("Size", Size);
			return dictionary;
		}
	}

	public ScheduledInsightsQueryLog(Guid pTenantId, string pQueryName, string pSiteGroup, int pCount, long pSize)
	{
		TenantId = pTenantId;
		QueryName = pQueryName;
		SiteGroup = pSiteGroup;
		Count = pCount;
		Size = pSize;
	}

	internal ScheduledInsightsQueryLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ScheduledInsightsQueryLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantId, string pQueryName, string pSiteGroup, int pCount, long pSize)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("QueryName", pQueryName);
		dictionary.Add("SiteGroup", pSiteGroup);
		dictionary.Add("Count", pCount);
		dictionary.Add("Size", pSize);
		SPSimpleUsageEventLog.WriteLog("ScheduledInsightsQueryLog", dictionary);
	}
}
