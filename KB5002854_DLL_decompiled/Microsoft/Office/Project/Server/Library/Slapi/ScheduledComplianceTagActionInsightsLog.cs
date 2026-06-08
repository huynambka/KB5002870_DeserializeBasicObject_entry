using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ScheduledComplianceTagActionInsightsLog : SPSimpleUsageEvent
{
	internal Guid TenantId;

	internal Guid TagId;

	internal string TagName;

	internal bool AutoDelete;

	internal bool BlockDelete;

	internal bool BlockEdit;

	internal int TagDuration;

	internal string ReviewerEmail;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("TagId", TagId);
			dictionary.Add("TagName", TagName);
			dictionary.Add("AutoDelete", AutoDelete);
			dictionary.Add("BlockDelete", BlockDelete);
			dictionary.Add("BlockEdit", BlockEdit);
			dictionary.Add("TagDuration", TagDuration);
			dictionary.Add("ReviewerEmail", ReviewerEmail);
			return dictionary;
		}
	}

	public ScheduledComplianceTagActionInsightsLog(Guid pTenantId, Guid pTagId, string pTagName, bool pAutoDelete, bool pBlockDelete, bool pBlockEdit, int pTagDuration, string pReviewerEmail)
	{
		TenantId = pTenantId;
		TagId = pTagId;
		TagName = pTagName;
		AutoDelete = pAutoDelete;
		BlockDelete = pBlockDelete;
		BlockEdit = pBlockEdit;
		TagDuration = pTagDuration;
		ReviewerEmail = pReviewerEmail;
	}

	internal ScheduledComplianceTagActionInsightsLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ScheduledComplianceTagActionInsightsLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantId, Guid pTagId, string pTagName, bool pAutoDelete, bool pBlockDelete, bool pBlockEdit, int pTagDuration, string pReviewerEmail)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("TagId", pTagId);
		dictionary.Add("TagName", pTagName);
		dictionary.Add("AutoDelete", pAutoDelete);
		dictionary.Add("BlockDelete", pBlockDelete);
		dictionary.Add("BlockEdit", pBlockEdit);
		dictionary.Add("TagDuration", pTagDuration);
		dictionary.Add("ReviewerEmail", pReviewerEmail);
		SPSimpleUsageEventLog.WriteLog("ScheduledComplianceTagActionInsightsLog", dictionary);
	}
}
