using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class QueryResultImpressionResult : SPSimpleUsageEvent
{
	internal int BlockType;

	internal int ResultPosition;

	internal string Url;

	internal string PageImpressionId;

	internal long DocId;

	internal string SiteId;

	internal string WebId;

	internal string ListId;

	internal string UniqueId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("BlockType", BlockType);
			dictionary.Add("ResultPosition", ResultPosition);
			dictionary.Add("Url", Url);
			dictionary.Add("PageImpressionId", PageImpressionId);
			dictionary.Add("DocId", DocId);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("WebId", WebId);
			dictionary.Add("ListId", ListId);
			dictionary.Add("UniqueId", UniqueId);
			return dictionary;
		}
	}

	public QueryResultImpressionResult(int pBlockType, int pResultPosition, string pUrl, string pPageImpressionId, long pDocId, string pSiteId, string pWebId, string pListId, string pUniqueId)
	{
		BlockType = pBlockType;
		ResultPosition = pResultPosition;
		Url = pUrl;
		PageImpressionId = pPageImpressionId;
		DocId = pDocId;
		SiteId = pSiteId;
		WebId = pWebId;
		ListId = pListId;
		UniqueId = pUniqueId;
	}

	internal QueryResultImpressionResult()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("QueryResultImpressionResult", PropertyDictionary);
	}

	public static void WriteLog(int pBlockType, int pResultPosition, string pUrl, string pPageImpressionId, long pDocId, string pSiteId, string pWebId, string pListId, string pUniqueId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("BlockType", pBlockType);
		dictionary.Add("ResultPosition", pResultPosition);
		dictionary.Add("Url", pUrl);
		dictionary.Add("PageImpressionId", pPageImpressionId);
		dictionary.Add("DocId", pDocId);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("ListId", pListId);
		dictionary.Add("UniqueId", pUniqueId);
		SPSimpleUsageEventLog.WriteLog("QueryResultImpressionResult", dictionary);
	}
}
