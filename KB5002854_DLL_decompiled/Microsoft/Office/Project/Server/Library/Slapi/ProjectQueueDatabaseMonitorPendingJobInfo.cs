using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ProjectQueueDatabaseMonitorPendingJobInfo : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal int PendingCount;

	internal DateTime QueryDateTime;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("PendingCount", PendingCount);
			dictionary.Add("QueryDateTime", QueryDateTime);
			return dictionary;
		}
	}

	public ProjectQueueDatabaseMonitorPendingJobInfo(Guid pSiteId, int pPendingCount, DateTime pQueryDateTime)
	{
		SiteId = pSiteId;
		PendingCount = pPendingCount;
		QueryDateTime = pQueryDateTime;
	}

	internal ProjectQueueDatabaseMonitorPendingJobInfo()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectQueueDatabaseMonitorPendingJobInfo", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, int pPendingCount, DateTime pQueryDateTime)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("PendingCount", pPendingCount);
		dictionary.Add("QueryDateTime", pQueryDateTime);
		SPSimpleUsageEventLog.WriteLog("ProjectQueueDatabaseMonitorPendingJobInfo", dictionary);
	}
}
