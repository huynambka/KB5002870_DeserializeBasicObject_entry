using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class UserMappingEvent : SPSimpleUsageEvent
{
	internal string Name;

	internal bool success;

	internal string detailedInfo;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Name", Name);
			dictionary.Add("success", success);
			dictionary.Add("detailedInfo", detailedInfo);
			return dictionary;
		}
	}

	public UserMappingEvent(string pName, bool psuccess, string pdetailedInfo)
	{
		Name = pName;
		success = psuccess;
		detailedInfo = pdetailedInfo;
	}

	internal UserMappingEvent()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("UserMappingEvent", PropertyDictionary);
	}

	public static void WriteLog(string pName, bool psuccess, string pdetailedInfo)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Name", pName);
		dictionary.Add("success", psuccess);
		dictionary.Add("detailedInfo", pdetailedInfo);
		SPSimpleUsageEventLog.WriteLog("UserMappingEvent", dictionary);
	}
}
