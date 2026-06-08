using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ProjectGridQueryLog : SPSimpleUsageEvent
{
	internal Guid CorrelationId;

	internal Guid SiteId;

	internal string SiteUrl;

	internal string TableName;

	internal int RowCount;

	internal int SortColumnCount;

	internal int GroupColumnCount;

	internal int FilterColumnCount;

	internal bool IsFirstSlice;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("CorrelationId", CorrelationId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("TableName", TableName);
			dictionary.Add("RowCount", RowCount);
			dictionary.Add("SortColumnCount", SortColumnCount);
			dictionary.Add("GroupColumnCount", GroupColumnCount);
			dictionary.Add("FilterColumnCount", FilterColumnCount);
			dictionary.Add("IsFirstSlice", IsFirstSlice);
			return dictionary;
		}
	}

	public ProjectGridQueryLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, string pTableName, int pRowCount, int pSortColumnCount, int pGroupColumnCount, int pFilterColumnCount, bool pIsFirstSlice)
	{
		CorrelationId = pCorrelationId;
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		TableName = pTableName;
		RowCount = pRowCount;
		SortColumnCount = pSortColumnCount;
		GroupColumnCount = pGroupColumnCount;
		FilterColumnCount = pFilterColumnCount;
		IsFirstSlice = pIsFirstSlice;
	}

	internal ProjectGridQueryLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectGridQueryLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pCorrelationId, Guid pSiteId, string pSiteUrl, string pTableName, int pRowCount, int pSortColumnCount, int pGroupColumnCount, int pFilterColumnCount, bool pIsFirstSlice)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("CorrelationId", pCorrelationId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("TableName", pTableName);
		dictionary.Add("RowCount", pRowCount);
		dictionary.Add("SortColumnCount", pSortColumnCount);
		dictionary.Add("GroupColumnCount", pGroupColumnCount);
		dictionary.Add("FilterColumnCount", pFilterColumnCount);
		dictionary.Add("IsFirstSlice", pIsFirstSlice);
		SPSimpleUsageEventLog.WriteLog("ProjectGridQueryLog", dictionary);
	}
}
