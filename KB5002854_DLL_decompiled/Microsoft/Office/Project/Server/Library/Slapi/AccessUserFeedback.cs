using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class AccessUserFeedback : SPSimpleUsageEvent
{
	internal string Tag;

	internal string Feedback;

	internal string UserAgent;

	internal DateTime ClientTime;

	internal int FeedbackType;

	internal string SessionId;

	internal string Misc;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Tag", Tag);
			dictionary.Add("Feedback", Feedback);
			dictionary.Add("UserAgent", UserAgent);
			dictionary.Add("ClientTime", ClientTime);
			dictionary.Add("FeedbackType", FeedbackType);
			dictionary.Add("SessionId", SessionId);
			dictionary.Add("Misc", Misc);
			return dictionary;
		}
	}

	public AccessUserFeedback(string pTag, string pFeedback, string pUserAgent, DateTime pClientTime, int pFeedbackType, string pSessionId, string pMisc)
	{
		Tag = pTag;
		Feedback = pFeedback;
		UserAgent = pUserAgent;
		ClientTime = pClientTime;
		FeedbackType = pFeedbackType;
		SessionId = pSessionId;
		Misc = pMisc;
	}

	internal AccessUserFeedback()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("AccessUserFeedback", PropertyDictionary);
	}

	public static void WriteLog(string pTag, string pFeedback, string pUserAgent, DateTime pClientTime, int pFeedbackType, string pSessionId, string pMisc)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Tag", pTag);
		dictionary.Add("Feedback", pFeedback);
		dictionary.Add("UserAgent", pUserAgent);
		dictionary.Add("ClientTime", pClientTime);
		dictionary.Add("FeedbackType", pFeedbackType);
		dictionary.Add("SessionId", pSessionId);
		dictionary.Add("Misc", pMisc);
		SPSimpleUsageEventLog.WriteLog("AccessUserFeedback", dictionary);
	}
}
