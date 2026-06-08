using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class ReliabilityLog : SPSimpleUsageEvent
{
	internal string Tag;

	internal int Level;

	internal string Message;

	internal string Misc;

	internal string UserAgent;

	internal DateTime ClientTime;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Tag", Tag);
			dictionary.Add("Level", Level);
			dictionary.Add("Message", Message);
			dictionary.Add("Misc", Misc);
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("ClientTime", ClientTime);
			return dictionary;
		}
	}

	public ReliabilityLog(string pTag, int pLevel, string pMessage, string pMisc, string pUserAgent, DateTime pClientTime)
	{
		Tag = pTag;
		Level = pLevel;
		Message = pMessage;
		Misc = pMisc;
		UserAgent = pUserAgent;
		ClientTime = pClientTime;
	}

	internal ReliabilityLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("ReliabilityLog", PropertyDictionary);
	}

	public static void WriteLog(string pTag, int pLevel, string pMessage, string pMisc, string pUserAgent, DateTime pClientTime)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Tag", pTag);
		dictionary.Add("Level", pLevel);
		dictionary.Add("Message", pMessage);
		dictionary.Add("Misc", pMisc);
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("ClientTime", pClientTime);
		SPSimpleUsageEventLog.WriteLog("ReliabilityLog", dictionary);
	}
}
