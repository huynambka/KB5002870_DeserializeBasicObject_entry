using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ProjectPDPInfoLog : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal Guid WebId;

	internal Guid ProjectId;

	internal Guid PDPId;

	internal string PDPName;

	internal string PDPWebPartId;

	internal string PDPWebPartTypeName;

	internal bool IsProjectWebPart;

	internal string SiteUrl;

	internal int PDPFieldCount;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("WebId", WebId);
			dictionary.Add("ProjectId", ProjectId);
			dictionary.Add("PDPId", PDPId);
			dictionary.Add("PDPName", PDPName);
			dictionary.Add("PDPWebPartId", PDPWebPartId);
			dictionary.Add("PDPWebPartTypeName", PDPWebPartTypeName);
			dictionary.Add("IsProjectWebPart", IsProjectWebPart);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("PDPFieldCount", PDPFieldCount);
			return dictionary;
		}
	}

	public ProjectPDPInfoLog(Guid pSiteId, Guid pWebId, Guid pProjectId, Guid pPDPId, string pPDPName, string pPDPWebPartId, string pPDPWebPartTypeName, bool pIsProjectWebPart, string pSiteUrl, int pPDPFieldCount)
	{
		SiteId = pSiteId;
		WebId = pWebId;
		ProjectId = pProjectId;
		PDPId = pPDPId;
		PDPName = pPDPName;
		PDPWebPartId = pPDPWebPartId;
		PDPWebPartTypeName = pPDPWebPartTypeName;
		IsProjectWebPart = pIsProjectWebPart;
		SiteUrl = pSiteUrl;
		PDPFieldCount = pPDPFieldCount;
	}

	internal ProjectPDPInfoLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectPDPInfoLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, Guid pWebId, Guid pProjectId, Guid pPDPId, string pPDPName, string pPDPWebPartId, string pPDPWebPartTypeName, bool pIsProjectWebPart, string pSiteUrl, int pPDPFieldCount)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("ProjectId", pProjectId);
		dictionary.Add("PDPId", pPDPId);
		dictionary.Add("PDPName", pPDPName);
		dictionary.Add("PDPWebPartId", pPDPWebPartId);
		dictionary.Add("PDPWebPartTypeName", pPDPWebPartTypeName);
		dictionary.Add("IsProjectWebPart", pIsProjectWebPart);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("PDPFieldCount", pPDPFieldCount);
		SPSimpleUsageEventLog.WriteLog("ProjectPDPInfoLog", dictionary);
	}
}
