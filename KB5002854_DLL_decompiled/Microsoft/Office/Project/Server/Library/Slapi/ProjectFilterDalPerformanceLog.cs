using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ProjectFilterDalPerformanceLog : SPSimpleUsageEvent
{
	internal Guid CorrelationId;

	internal Guid SiteId;

	internal string SiteUrl;

	internal Guid ViewUid;

	internal string DataSetName;

	internal string TableName;

	internal int FieldsQueriedCount;

	internal int ServerSideFiltersCount;

	internal int LocalCFServerSideFiltersCount;

	internal int EnterpriseCFServerSideFiltersCount;

	internal int LocalCFsUsedCount;

	internal int EnterpriseCFsUsedCount;

	internal DateTime SQLQueryStart;

	internal DateTime SQLQueryEnd;

	internal bool SQLQueryFailed;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("CorrelationId", CorrelationId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("ViewUid", ViewUid);
			dictionary.Add("DataSetName", DataSetName);
			dictionary.Add("TableName", TableName);
			dictionary.Add("FieldsQueriedCount", FieldsQueriedCount);
			dictionary.Add("ServerSideFiltersCount", ServerSideFiltersCount);
			dictionary.Add("LocalCFServerSideFiltersCount", LocalCFServerSideFiltersCount);
			dictionary.Add("EnterpriseCFServerSideFiltersCount", EnterpriseCFServerSideFiltersCount);
			dictionary.Add("LocalCFsUsedCount", LocalCFsUsedCount);
			dictionary.Add("EnterpriseCFsUsedCount", EnterpriseCFsUsedCount);
			dictionary.Add("SQLQueryStart", SQLQueryStart);
			dictionary.Add("SQLQueryEnd", SQLQueryEnd);
			dictionary.Add("SQLQueryFailed", SQLQueryFailed);
			return dictionary;
		}
	}

	public ProjectFilterDalPerformanceLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, Guid pViewUid, string pDataSetName, string pTableName, int pFieldsQueriedCount, int pServerSideFiltersCount, int pLocalCFServerSideFiltersCount, int pEnterpriseCFServerSideFiltersCount, int pLocalCFsUsedCount, int pEnterpriseCFsUsedCount, DateTime pSQLQueryStart, DateTime pSQLQueryEnd, bool pSQLQueryFailed)
	{
		CorrelationId = pCorrelationId;
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		ViewUid = pViewUid;
		DataSetName = pDataSetName;
		TableName = pTableName;
		FieldsQueriedCount = pFieldsQueriedCount;
		ServerSideFiltersCount = pServerSideFiltersCount;
		LocalCFServerSideFiltersCount = pLocalCFServerSideFiltersCount;
		EnterpriseCFServerSideFiltersCount = pEnterpriseCFServerSideFiltersCount;
		LocalCFsUsedCount = pLocalCFsUsedCount;
		EnterpriseCFsUsedCount = pEnterpriseCFsUsedCount;
		SQLQueryStart = pSQLQueryStart;
		SQLQueryEnd = pSQLQueryEnd;
		SQLQueryFailed = pSQLQueryFailed;
	}

	internal ProjectFilterDalPerformanceLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectFilterDalPerformanceLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, Guid pViewUid, string pDataSetName, string pTableName, int pFieldsQueriedCount, int pServerSideFiltersCount, int pLocalCFServerSideFiltersCount, int pEnterpriseCFServerSideFiltersCount, int pLocalCFsUsedCount, int pEnterpriseCFsUsedCount, DateTime pSQLQueryStart, DateTime pSQLQueryEnd, bool pSQLQueryFailed)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("CorrelationId", pCorrelationId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("ViewUid", pViewUid);
		dictionary.Add("DataSetName", pDataSetName);
		dictionary.Add("TableName", pTableName);
		dictionary.Add("FieldsQueriedCount", pFieldsQueriedCount);
		dictionary.Add("ServerSideFiltersCount", pServerSideFiltersCount);
		dictionary.Add("LocalCFServerSideFiltersCount", pLocalCFServerSideFiltersCount);
		dictionary.Add("EnterpriseCFServerSideFiltersCount", pEnterpriseCFServerSideFiltersCount);
		dictionary.Add("LocalCFsUsedCount", pLocalCFsUsedCount);
		dictionary.Add("EnterpriseCFsUsedCount", pEnterpriseCFsUsedCount);
		dictionary.Add("SQLQueryStart", pSQLQueryStart);
		dictionary.Add("SQLQueryEnd", pSQLQueryEnd);
		dictionary.Add("SQLQueryFailed", pSQLQueryFailed);
		SPSimpleUsageEventLog.WriteLog("ProjectFilterDalPerformanceLog", dictionary);
	}
}
