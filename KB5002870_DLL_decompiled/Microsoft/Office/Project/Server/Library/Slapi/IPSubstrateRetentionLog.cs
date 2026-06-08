using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class IPSubstrateRetentionLog : SPSimpleUsageEvent
{
	internal Guid SiteSubscriptionId;

	internal DateTime StartTime;

	internal DateTime EndTime;

	internal string ActionType;

	internal int TotalItems;

	internal int SuccessItems;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteSubscriptionId", SiteSubscriptionId);
			dictionary.Add("StartTime", StartTime);
			dictionary.Add("EndTime", EndTime);
			dictionary.Add("ActionType", ActionType);
			dictionary.Add("TotalItems", TotalItems);
			dictionary.Add("SuccessItems", SuccessItems);
			return dictionary;
		}
	}

	public IPSubstrateRetentionLog(Guid pSiteSubscriptionId, DateTime pStartTime, DateTime pEndTime, string pActionType, int pTotalItems, int pSuccessItems)
	{
		SiteSubscriptionId = pSiteSubscriptionId;
		StartTime = pStartTime;
		EndTime = pEndTime;
		ActionType = pActionType;
		TotalItems = pTotalItems;
		SuccessItems = pSuccessItems;
	}

	internal IPSubstrateRetentionLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("IPSubstrateRetentionLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteSubscriptionId, DateTime pStartTime, DateTime pEndTime, string pActionType, int pTotalItems, int pSuccessItems)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteSubscriptionId", pSiteSubscriptionId);
		dictionary.Add("StartTime", pStartTime);
		dictionary.Add("EndTime", pEndTime);
		dictionary.Add("ActionType", pActionType);
		dictionary.Add("TotalItems", pTotalItems);
		dictionary.Add("SuccessItems", pSuccessItems);
		SPSimpleUsageEventLog.WriteLog("IPSubstrateRetentionLog", dictionary);
	}
}
