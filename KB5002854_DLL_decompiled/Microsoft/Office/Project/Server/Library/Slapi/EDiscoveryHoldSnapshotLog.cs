using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class EDiscoveryHoldSnapshotLog : SPSimpleUsageEvent
{
	internal Guid SiteSubscriptionId;

	internal Guid EDiscoverySiteId;

	internal Guid CaseId;

	internal int ContainerType;

	internal Guid HoldId;

	internal int SourceType;

	internal int SourceId;

	internal Guid SiteId;

	internal Guid WebId;

	internal string ExchangeDN;

	internal int HoldStatus;

	internal string Email;

	internal Guid ExchangeGuid;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteSubscriptionId", SiteSubscriptionId);
			dictionary.Add("EDiscoverySiteId", EDiscoverySiteId);
			dictionary.Add("CaseId", CaseId);
			dictionary.Add("ContainerType", ContainerType);
			dictionary.Add("HoldId", HoldId);
			dictionary.Add("SourceType", SourceType);
			dictionary.Add("SourceId", SourceId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("WebId", WebId);
			dictionary.Add("ExchangeDN", ExchangeDN);
			dictionary.Add("HoldStatus", HoldStatus);
			dictionary.Add("Email", Email);
			dictionary.Add("ExchangeGuid", ExchangeGuid);
			return dictionary;
		}
	}

	public EDiscoveryHoldSnapshotLog(Guid pSiteSubscriptionId, Guid pEDiscoverySiteId, Guid pCaseId, int pContainerType, Guid pHoldId, int pSourceType, int pSourceId, Guid pSiteId, Guid pWebId, string pExchangeDN, int pHoldStatus, string pEmail, Guid pExchangeGuid)
	{
		SiteSubscriptionId = pSiteSubscriptionId;
		EDiscoverySiteId = pEDiscoverySiteId;
		CaseId = pCaseId;
		ContainerType = pContainerType;
		HoldId = pHoldId;
		SourceType = pSourceType;
		SourceId = pSourceId;
		SiteId = pSiteId;
		WebId = pWebId;
		ExchangeDN = pExchangeDN;
		HoldStatus = pHoldStatus;
		Email = pEmail;
		ExchangeGuid = pExchangeGuid;
	}

	internal EDiscoveryHoldSnapshotLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("EDiscoveryHoldSnapshotLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteSubscriptionId, Guid pEDiscoverySiteId, Guid pCaseId, int pContainerType, Guid pHoldId, int pSourceType, int pSourceId, Guid pSiteId, Guid pWebId, string pExchangeDN, int pHoldStatus, string pEmail, Guid pExchangeGuid)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteSubscriptionId", pSiteSubscriptionId);
		dictionary.Add("EDiscoverySiteId", pEDiscoverySiteId);
		dictionary.Add("CaseId", pCaseId);
		dictionary.Add("ContainerType", pContainerType);
		dictionary.Add("HoldId", pHoldId);
		dictionary.Add("SourceType", pSourceType);
		dictionary.Add("SourceId", pSourceId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("ExchangeDN", pExchangeDN);
		dictionary.Add("HoldStatus", pHoldStatus);
		dictionary.Add("Email", pEmail);
		dictionary.Add("ExchangeGuid", pExchangeGuid);
		SPSimpleUsageEventLog.WriteLog("EDiscoveryHoldSnapshotLog", dictionary);
	}
}
