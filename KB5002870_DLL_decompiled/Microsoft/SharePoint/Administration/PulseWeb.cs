using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class PulseWeb : SPSimpleUsageEvent
{
	internal string EventType;

	internal string Message;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("EventType", EventType);
			dictionary.Add("Message", Message);
			return dictionary;
		}
	}

	public PulseWeb(string pEventType, string pMessage)
	{
		EventType = pEventType;
		Message = pMessage;
	}

	internal PulseWeb()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("PulseWeb", PropertyDictionary);
	}

	public static void WriteLog(string pEventType, string pMessage)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("EventType", pEventType);
		dictionary.Add("Message", pMessage);
		SPSimpleUsageEventLog.WriteLog("PulseWeb", dictionary);
	}
}
