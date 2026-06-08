using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SPSocialFollowing : SPSimpleUsageEvent
{
	internal string FollowingType;

	internal string TargetObjectType;

	internal string TargetObjectId;

	internal string ResultType;

	internal string YammerSwitchOn;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("FollowingType", FollowingType);
			dictionary.Add("TargetObjectType", TargetObjectType);
			dictionary.Add("TargetObjectId", TargetObjectId);
			dictionary.Add("ResultType", ResultType);
			dictionary.Add("YammerSwitchOn", YammerSwitchOn);
			return dictionary;
		}
	}

	public SPSocialFollowing(string pFollowingType, string pTargetObjectType, string pTargetObjectId, string pResultType, string pYammerSwitchOn)
	{
		FollowingType = pFollowingType;
		TargetObjectType = pTargetObjectType;
		TargetObjectId = pTargetObjectId;
		ResultType = pResultType;
		YammerSwitchOn = pYammerSwitchOn;
	}

	internal SPSocialFollowing()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPSocialFollowing", PropertyDictionary);
	}

	public static void WriteLog(string pFollowingType, string pTargetObjectType, string pTargetObjectId, string pResultType, string pYammerSwitchOn)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("FollowingType", pFollowingType);
		dictionary.Add("TargetObjectType", pTargetObjectType);
		dictionary.Add("TargetObjectId", pTargetObjectId);
		dictionary.Add("ResultType", pResultType);
		dictionary.Add("YammerSwitchOn", pYammerSwitchOn);
		SPSimpleUsageEventLog.WriteLog("SPSocialFollowing", dictionary);
	}
}
