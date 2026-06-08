using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class TouchApp2 : SPSimpleUsageEvent
{
	internal string Tag;

	internal int Level;

	internal string Message;

	internal string UserAgent;

	internal string LastSeenCorrelationId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Tag", Tag);
			dictionary.Add("Level", Level);
			dictionary.Add("Message", Message);
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("LastSeenCorrelationId", LastSeenCorrelationId);
			return dictionary;
		}
	}

	public TouchApp2(string pTag, int pLevel, string pMessage, string pUserAgent, string pLastSeenCorrelationId)
	{
		Tag = pTag;
		Level = pLevel;
		Message = pMessage;
		UserAgent = pUserAgent;
		LastSeenCorrelationId = pLastSeenCorrelationId;
	}

	internal TouchApp2()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("TouchApp2", PropertyDictionary);
	}

	public static void WriteLog(string pTag, int pLevel, string pMessage, string pUserAgent, string pLastSeenCorrelationId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Tag", pTag);
		dictionary.Add("Level", pLevel);
		dictionary.Add("Message", pMessage);
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("LastSeenCorrelationId", pLastSeenCorrelationId);
		SPSimpleUsageEventLog.WriteLog("TouchApp2", dictionary);
	}
}
