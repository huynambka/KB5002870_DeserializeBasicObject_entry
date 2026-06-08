using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SPSocialNewPost : SPSimpleUsageEvent
{
	internal string MBEntityType;

	internal string SiteId;

	internal string WebId;

	internal string PostType;

	internal int Length;

	internal int Mentions;

	internal int Tags;

	internal int Links;

	internal int Attachments;

	internal string RootPostId;

	internal string YammerSwitchOn;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("MBEntityType", MBEntityType);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("WebId", WebId);
			dictionary.Add("PostType", PostType);
			dictionary.Add("Length", Length);
			dictionary.Add("Mentions", Mentions);
			dictionary.Add("Tags", Tags);
			dictionary.Add("Links", Links);
			dictionary.Add("Attachments", Attachments);
			dictionary.Add("RootPostId", RootPostId);
			dictionary.Add("YammerSwitchOn", YammerSwitchOn);
			return dictionary;
		}
	}

	public SPSocialNewPost(string pMBEntityType, string pSiteId, string pWebId, string pPostType, int pLength, int pMentions, int pTags, int pLinks, int pAttachments, string pRootPostId, string pYammerSwitchOn)
	{
		MBEntityType = pMBEntityType;
		SiteId = pSiteId;
		WebId = pWebId;
		PostType = pPostType;
		Length = pLength;
		Mentions = pMentions;
		Tags = pTags;
		Links = pLinks;
		Attachments = pAttachments;
		RootPostId = pRootPostId;
		YammerSwitchOn = pYammerSwitchOn;
	}

	internal SPSocialNewPost()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPSocialNewPost", PropertyDictionary);
	}

	public static void WriteLog(string pMBEntityType, string pSiteId, string pWebId, string pPostType, int pLength, int pMentions, int pTags, int pLinks, int pAttachments, string pRootPostId, string pYammerSwitchOn)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("MBEntityType", pMBEntityType);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("PostType", pPostType);
		dictionary.Add("Length", pLength);
		dictionary.Add("Mentions", pMentions);
		dictionary.Add("Tags", pTags);
		dictionary.Add("Links", pLinks);
		dictionary.Add("Attachments", pAttachments);
		dictionary.Add("RootPostId", pRootPostId);
		dictionary.Add("YammerSwitchOn", pYammerSwitchOn);
		SPSimpleUsageEventLog.WriteLog("SPSocialNewPost", dictionary);
	}
}
