using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SiteFlagsUsageLog : SPSimpleUsageEvent
{
	internal long UserId;

	internal Guid SiteId;

	internal string SiteUrl;

	internal string PropertyName;

	internal long PropertyOldValue;

	internal long PropertyNewValue;

	internal string ProcessName;

	internal long ProcessId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("UserId", UserId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("PropertyName", PropertyName);
			dictionary.Add("PropertyOldValue", PropertyOldValue);
			dictionary.Add("PropertyNewValue", PropertyNewValue);
			dictionary.Add("ProcessName", ProcessName);
			dictionary.Add("ProcessId", ProcessId);
			return dictionary;
		}
	}

	public SiteFlagsUsageLog(long pUserId, Guid pSiteId, string pSiteUrl, string pPropertyName, long pPropertyOldValue, long pPropertyNewValue, string pProcessName, long pProcessId)
	{
		UserId = pUserId;
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		PropertyName = pPropertyName;
		PropertyOldValue = pPropertyOldValue;
		PropertyNewValue = pPropertyNewValue;
		ProcessName = pProcessName;
		ProcessId = pProcessId;
	}

	internal SiteFlagsUsageLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SiteFlagsUsageLog", PropertyDictionary);
	}

	public static void WriteLog(long pUserId, Guid pSiteId, string pSiteUrl, string pPropertyName, long pPropertyOldValue, long pPropertyNewValue, string pProcessName, long pProcessId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("UserId", pUserId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("PropertyName", pPropertyName);
		dictionary.Add("PropertyOldValue", pPropertyOldValue);
		dictionary.Add("PropertyNewValue", pPropertyNewValue);
		dictionary.Add("ProcessName", pProcessName);
		dictionary.Add("ProcessId", pProcessId);
		SPSimpleUsageEventLog.WriteLog("SiteFlagsUsageLog", dictionary);
	}
}
