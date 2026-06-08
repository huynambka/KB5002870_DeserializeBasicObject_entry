using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class EdiscoveryHoldUpdateLog : SPSimpleUsageEvent
{
	internal Guid SiteSubscriptionId;

	internal Guid EDiscoverySiteId;

	internal Guid CaseId;

	internal Guid HoldId;

	internal string ActionType;

	internal string SourceType;

	internal string HoldStatus;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteSubscriptionId", SiteSubscriptionId);
			dictionary.Add("EDiscoverySiteId", EDiscoverySiteId);
			dictionary.Add("CaseId", CaseId);
			dictionary.Add("HoldId", HoldId);
			dictionary.Add("ActionType", ActionType);
			dictionary.Add("SourceType", SourceType);
			dictionary.Add("HoldStatus", HoldStatus);
			return dictionary;
		}
	}

	public EdiscoveryHoldUpdateLog(Guid pSiteSubscriptionId, Guid pEDiscoverySiteId, Guid pCaseId, Guid pHoldId, string pActionType, string pSourceType, string pHoldStatus)
	{
		SiteSubscriptionId = pSiteSubscriptionId;
		EDiscoverySiteId = pEDiscoverySiteId;
		CaseId = pCaseId;
		HoldId = pHoldId;
		ActionType = pActionType;
		SourceType = pSourceType;
		HoldStatus = pHoldStatus;
	}

	internal EdiscoveryHoldUpdateLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("EdiscoveryHoldUpdateLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteSubscriptionId, Guid pEDiscoverySiteId, Guid pCaseId, Guid pHoldId, string pActionType, string pSourceType, string pHoldStatus)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteSubscriptionId", pSiteSubscriptionId);
		dictionary.Add("EDiscoverySiteId", pEDiscoverySiteId);
		dictionary.Add("CaseId", pCaseId);
		dictionary.Add("HoldId", pHoldId);
		dictionary.Add("ActionType", pActionType);
		dictionary.Add("SourceType", pSourceType);
		dictionary.Add("HoldStatus", pHoldStatus);
		SPSimpleUsageEventLog.WriteLog("EdiscoveryHoldUpdateLog", dictionary);
	}
}
