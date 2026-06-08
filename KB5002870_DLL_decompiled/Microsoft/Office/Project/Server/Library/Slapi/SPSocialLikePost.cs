using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SPSocialLikePost : SPSimpleUsageEvent
{
	internal string MBEntityType;

	internal string SiteId;

	internal string WebId;

	internal string LikeOp;

	internal string TargetedPost;

	internal int Likers;

	internal string YammerSwitchOn;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("MBEntityType", MBEntityType);
			dictionary.Add("SiteId", SiteId);
			dictionary.Add("WebId", WebId);
			dictionary.Add("LikeOp", LikeOp);
			dictionary.Add("TargetedPost", TargetedPost);
			dictionary.Add("Likers", Likers);
			dictionary.Add("YammerSwitchOn", YammerSwitchOn);
			return dictionary;
		}
	}

	public SPSocialLikePost(string pMBEntityType, string pSiteId, string pWebId, string pLikeOp, string pTargetedPost, int pLikers, string pYammerSwitchOn)
	{
		MBEntityType = pMBEntityType;
		SiteId = pSiteId;
		WebId = pWebId;
		LikeOp = pLikeOp;
		TargetedPost = pTargetedPost;
		Likers = pLikers;
		YammerSwitchOn = pYammerSwitchOn;
	}

	internal SPSocialLikePost()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPSocialLikePost", PropertyDictionary);
	}

	public static void WriteLog(string pMBEntityType, string pSiteId, string pWebId, string pLikeOp, string pTargetedPost, int pLikers, string pYammerSwitchOn)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("MBEntityType", pMBEntityType);
		dictionary.Add("SiteId", pSiteId);
		dictionary.Add("WebId", pWebId);
		dictionary.Add("LikeOp", pLikeOp);
		dictionary.Add("TargetedPost", pTargetedPost);
		dictionary.Add("Likers", pLikers);
		dictionary.Add("YammerSwitchOn", pYammerSwitchOn);
		SPSimpleUsageEventLog.WriteLog("SPSocialLikePost", dictionary);
	}
}
