using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SPUserProfilePage : SPSimpleUsageEvent
{
	internal string Action;

	internal string ProfileOwner;

	internal string YammerSwitchOn;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Action", Action);
			dictionary.Add("ProfileOwner", ProfileOwner);
			dictionary.Add("YammerSwitchOn", YammerSwitchOn);
			return dictionary;
		}
	}

	public SPUserProfilePage(string pAction, string pProfileOwner, string pYammerSwitchOn)
	{
		Action = pAction;
		ProfileOwner = pProfileOwner;
		YammerSwitchOn = pYammerSwitchOn;
	}

	internal SPUserProfilePage()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPUserProfilePage", PropertyDictionary);
	}

	public static void WriteLog(string pAction, string pProfileOwner, string pYammerSwitchOn)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Action", pAction);
		dictionary.Add("ProfileOwner", pProfileOwner);
		dictionary.Add("YammerSwitchOn", pYammerSwitchOn);
		SPSimpleUsageEventLog.WriteLog("SPUserProfilePage", dictionary);
	}
}
