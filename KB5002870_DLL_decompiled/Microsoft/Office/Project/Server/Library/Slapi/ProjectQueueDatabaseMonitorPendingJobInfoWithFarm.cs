using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ProjectQueueDatabaseMonitorPendingJobInfoWithFarm : SPSimpleUsageEvent
{
	internal int FarmId;

	internal string FarmLabel;

	internal Guid SiteId;

	internal string SiteUrl;

	internal int PendingCount;

	internal DateTime QueryDateTime;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("FarmId", FarmId);
			dictionary.Add("FarmLabel", FarmLabel);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("PendingCount", PendingCount);
			dictionary.Add("QueryDateTime", QueryDateTime);
			return dictionary;
		}
	}

	public ProjectQueueDatabaseMonitorPendingJobInfoWithFarm(int pFarmId, string pFarmLabel, Guid pSiteId, string pSiteUrl, int pPendingCount, DateTime pQueryDateTime)
	{
		FarmId = pFarmId;
		FarmLabel = pFarmLabel;
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		PendingCount = pPendingCount;
		QueryDateTime = pQueryDateTime;
	}

	internal ProjectQueueDatabaseMonitorPendingJobInfoWithFarm()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectQueueDatabaseMonitorPendingJobInfoWithFarm", PropertyDictionary);
	}

	public static void WriteLog(int pFarmId, string pFarmLabel, Guid pSiteId, string pSiteUrl, int pPendingCount, DateTime pQueryDateTime)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("FarmId", pFarmId);
		dictionary.Add("FarmLabel", pFarmLabel);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("PendingCount", pPendingCount);
		dictionary.Add("QueryDateTime", pQueryDateTime);
		SPSimpleUsageEventLog.WriteLog("ProjectQueueDatabaseMonitorPendingJobInfoWithFarm", dictionary);
	}
}
