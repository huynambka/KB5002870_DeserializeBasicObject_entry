using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class SPSocialActionLog : SPSimpleUsageEvent
{
	internal string Name;

	internal string MBEntityType;

	internal string YammerSwitchOn;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Name", Name);
			dictionary.Add("MBEntityType", MBEntityType);
			dictionary.Add("YammerSwitchOn", YammerSwitchOn);
			return dictionary;
		}
	}

	public SPSocialActionLog(string pName, string pMBEntityType, string pYammerSwitchOn)
	{
		Name = pName;
		MBEntityType = pMBEntityType;
		YammerSwitchOn = pYammerSwitchOn;
	}

	internal SPSocialActionLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SPSocialActionLog", PropertyDictionary);
	}

	public static void WriteLog(string pName, string pMBEntityType, string pYammerSwitchOn)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Name", pName);
		dictionary.Add("MBEntityType", pMBEntityType);
		dictionary.Add("YammerSwitchOn", pYammerSwitchOn);
		SPSimpleUsageEventLog.WriteLog("SPSocialActionLog", dictionary);
	}
}
