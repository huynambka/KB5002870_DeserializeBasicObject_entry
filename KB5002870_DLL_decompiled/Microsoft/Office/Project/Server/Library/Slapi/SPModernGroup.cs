using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SPModernGroup : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal Guid GroupId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("GroupId", GroupId);
			return dictionary;
		}
	}

	public SPModernGroup(Guid pSiteId, Guid pGroupId)
	{
		SiteId = pSiteId;
		GroupId = pGroupId;
	}

	internal SPModernGroup()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPModernGroup", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, Guid pGroupId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("GroupId", pGroupId);
		SPSimpleUsageEventLog.WriteLog("SPModernGroup", dictionary);
	}
}
