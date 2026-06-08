using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ErrorAspxLogging : SPSimpleUsageEvent
{
	internal string PUID;

	internal string Url;

	internal string CallingFunction;

	internal string CallStack;

	internal string DisplayTitle;

	internal string DisplayDescription;

	internal string DisplayDetails;

	internal string UserAgent;

	internal bool IsIncidentTriggered;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PUID", PUID);
			dictionary.Add("Url", Url);
			dictionary.Add("CallingFunction", CallingFunction);
			dictionary.Add("CallStack", CallStack);
			dictionary.Add("DisplayTitle", DisplayTitle);
			dictionary.Add("DisplayDescription", DisplayDescription);
			dictionary.Add("DisplayDetails", DisplayDetails);
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("IsIncidentTriggered", IsIncidentTriggered);
			return dictionary;
		}
	}

	public ErrorAspxLogging(string pPUID, string pUrl, string pCallingFunction, string pCallStack, string pDisplayTitle, string pDisplayDescription, string pDisplayDetails, string pUserAgent, bool pIsIncidentTriggered)
	{
		PUID = pPUID;
		Url = pUrl;
		CallingFunction = pCallingFunction;
		CallStack = pCallStack;
		DisplayTitle = pDisplayTitle;
		DisplayDescription = pDisplayDescription;
		DisplayDetails = pDisplayDetails;
		UserAgent = pUserAgent;
		IsIncidentTriggered = pIsIncidentTriggered;
	}

	internal ErrorAspxLogging()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ErrorAspxLogging", PropertyDictionary);
	}

	public static void WriteLog(string pPUID, string pUrl, string pCallingFunction, string pCallStack, string pDisplayTitle, string pDisplayDescription, string pDisplayDetails, string pUserAgent, bool pIsIncidentTriggered)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PUID", pPUID);
		dictionary.Add("Url", pUrl);
		dictionary.Add("CallingFunction", pCallingFunction);
		dictionary.Add("CallStack", pCallStack);
		dictionary.Add("DisplayTitle", pDisplayTitle);
		dictionary.Add("DisplayDescription", pDisplayDescription);
		dictionary.Add("DisplayDetails", pDisplayDetails);
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("IsIncidentTriggered", pIsIncidentTriggered);
		SPSimpleUsageEventLog.WriteLog("ErrorAspxLogging", dictionary);
	}
}
