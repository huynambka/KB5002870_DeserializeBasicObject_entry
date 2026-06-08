using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SPSocialGetFeed : SPSimpleUsageEvent
{
	internal string MBEntityType;

	internal string SiteId;

	internal string WebId;

	internal string FeedSource;

	internal string Newest;

	internal string YammerSwitchOn;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("MBEntityType", MBEntityType);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("WebId", WebId);
			dictionary.Add("FeedSource", FeedSource);
			dictionary.Add("Newest", Newest);
			dictionary.Add("YammerSwitchOn", YammerSwitchOn);
			return dictionary;
		}
	}

	public SPSocialGetFeed(string pMBEntityType, string pSiteId, string pWebId, string pFeedSource, string pNewest, string pYammerSwitchOn)
	{
		MBEntityType = pMBEntityType;
		SiteId = pSiteId;
		WebId = pWebId;
		FeedSource = pFeedSource;
		Newest = pNewest;
		YammerSwitchOn = pYammerSwitchOn;
	}

	internal SPSocialGetFeed()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPSocialGetFeed", PropertyDictionary);
	}

	public static void WriteLog(string pMBEntityType, string pSiteId, string pWebId, string pFeedSource, string pNewest, string pYammerSwitchOn)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("MBEntityType", pMBEntityType);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("FeedSource", pFeedSource);
		dictionary.Add("Newest", pNewest);
		dictionary.Add("YammerSwitchOn", pYammerSwitchOn);
		SPSimpleUsageEventLog.WriteLog("SPSocialGetFeed", dictionary);
	}
}
