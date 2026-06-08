using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ScheduledRetentionInsightsLog : SPSimpleUsageEvent
{
	internal Guid TenantId;

	internal long SizeCovered;

	internal long SizeNotCovered;

	internal string Workload;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("TenantId", TenantId);
			dictionary.Add("SizeCovered", SizeCovered);
			dictionary.Add("SizeNotCovered", SizeNotCovered);
			dictionary.Add("Workload", Workload);
			return dictionary;
		}
	}

	public ScheduledRetentionInsightsLog(Guid pTenantId, long pSizeCovered, long pSizeNotCovered, string pWorkload)
	{
		TenantId = pTenantId;
		SizeCovered = pSizeCovered;
		SizeNotCovered = pSizeNotCovered;
		Workload = pWorkload;
	}

	internal ScheduledRetentionInsightsLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ScheduledRetentionInsightsLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pTenantId, long pSizeCovered, long pSizeNotCovered, string pWorkload)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("TenantId", pTenantId);
		dictionary.Add("SizeCovered", pSizeCovered);
		dictionary.Add("SizeNotCovered", pSizeNotCovered);
		dictionary.Add("Workload", pWorkload);
		SPSimpleUsageEventLog.WriteLog("ScheduledRetentionInsightsLog", dictionary);
	}
}
