using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class ProjectUsageData : SPSimpleUsageEvent
{
	internal Guid SiteId;

	internal string SiteUrl;

	internal string Action;

	internal string Entity;

	internal string Source;

	internal Guid EntityUid;

	internal string PropertyBag;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("SiteUrl", SiteUrl);
			dictionary.Add("Action", Action);
			dictionary.Add("Entity", Entity);
			dictionary.Add("Source", Source);
			dictionary.Add("EntityUid", EntityUid);
			dictionary.Add("PropertyBag", PropertyBag);
			return dictionary;
		}
	}

	public ProjectUsageData(Guid pSiteId, string pSiteUrl, string pAction, string pEntity, string pSource, Guid pEntityUid, string pPropertyBag)
	{
		SiteId = pSiteId;
		SiteUrl = pSiteUrl;
		Action = pAction;
		Entity = pEntity;
		Source = pSource;
		EntityUid = pEntityUid;
		PropertyBag = pPropertyBag;
	}

	internal ProjectUsageData()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ProjectUsageData", PropertyDictionary);
	}

	public static void WriteLog(Guid pSiteId, string pSiteUrl, string pAction, string pEntity, string pSource, Guid pEntityUid, string pPropertyBag)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("SiteUrl", pSiteUrl);
		dictionary.Add("Action", pAction);
		dictionary.Add("Entity", pEntity);
		dictionary.Add("Source", pSource);
		dictionary.Add("EntityUid", pEntityUid);
		dictionary.Add("PropertyBag", pPropertyBag);
		SPSimpleUsageEventLog.WriteLog("ProjectUsageData", dictionary);
	}
}
