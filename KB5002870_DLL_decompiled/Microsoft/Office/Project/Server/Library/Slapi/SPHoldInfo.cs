using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SPHoldInfo : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal Guid HoldId;

	internal Guid CaseId;

	internal DateTime HoldAddedDate;

	internal DateTime HoldDeletedDate;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("HoldId", HoldId);
			dictionary.Add("CaseId", CaseId);
			dictionary.Add("HoldAddedDate", HoldAddedDate);
			dictionary.Add("HoldDeletedDate", HoldDeletedDate);
			return dictionary;
		}
	}

	public SPHoldInfo(Guid pSiteId, Guid pHoldId, Guid pCaseId, DateTime pHoldAddedDate, DateTime pHoldDeletedDate)
	{
		SiteId = pSiteId;
		HoldId = pHoldId;
		CaseId = pCaseId;
		HoldAddedDate = pHoldAddedDate;
		HoldDeletedDate = pHoldDeletedDate;
	}

	internal SPHoldInfo()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPHoldInfo", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, Guid pHoldId, Guid pCaseId, DateTime pHoldAddedDate, DateTime pHoldDeletedDate)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("HoldId", pHoldId);
		dictionary.Add("CaseId", pCaseId);
		dictionary.Add("HoldAddedDate", pHoldAddedDate);
		dictionary.Add("HoldDeletedDate", pHoldDeletedDate);
		SPSimpleUsageEventLog.WriteLog("SPHoldInfo", dictionary);
	}
}
