using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ProjectCustomFieldFilterDalPerformanceLog : SPSimpleUsageEvent
{
	internal Guid CorrelationId;

	internal Guid SiteId;

	internal string SiteUrl;

	internal int LocalCFsDisplayedCount;

	internal int EnterpriseCFSDisplayedCount;

	internal DateTime CFSQLQueryStart;

	internal DateTime CFSQLQueryEnd;

	internal bool CFSQLQueryFailed;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("CorrelationId", CorrelationId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("LocalCFsDisplayedCount", LocalCFsDisplayedCount);
			dictionary.Add("EnterpriseCFSDisplayedCount", EnterpriseCFSDisplayedCount);
			dictionary.Add("CFSQLQueryStart", CFSQLQueryStart);
			dictionary.Add("CFSQLQueryEnd", CFSQLQueryEnd);
			dictionary.Add("CFSQLQueryFailed", CFSQLQueryFailed);
			return dictionary;
		}
	}

	public ProjectCustomFieldFilterDalPerformanceLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, int pLocalCFsDisplayedCount, int pEnterpriseCFSDisplayedCount, DateTime pCFSQLQueryStart, DateTime pCFSQLQueryEnd, bool pCFSQLQueryFailed)
	{
		CorrelationId = pCorrelationId;
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		LocalCFsDisplayedCount = pLocalCFsDisplayedCount;
		EnterpriseCFSDisplayedCount = pEnterpriseCFSDisplayedCount;
		CFSQLQueryStart = pCFSQLQueryStart;
		CFSQLQueryEnd = pCFSQLQueryEnd;
		CFSQLQueryFailed = pCFSQLQueryFailed;
	}

	internal ProjectCustomFieldFilterDalPerformanceLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectCustomFieldFilterDalPerformanceLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, int pLocalCFsDisplayedCount, int pEnterpriseCFSDisplayedCount, DateTime pCFSQLQueryStart, DateTime pCFSQLQueryEnd, bool pCFSQLQueryFailed)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("CorrelationId", pCorrelationId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("LocalCFsDisplayedCount", pLocalCFsDisplayedCount);
		dictionary.Add("EnterpriseCFSDisplayedCount", pEnterpriseCFSDisplayedCount);
		dictionary.Add("CFSQLQueryStart", pCFSQLQueryStart);
		dictionary.Add("CFSQLQueryEnd", pCFSQLQueryEnd);
		dictionary.Add("CFSQLQueryFailed", pCFSQLQueryFailed);
		SPSimpleUsageEventLog.WriteLog("ProjectCustomFieldFilterDalPerformanceLog", dictionary);
	}
}
