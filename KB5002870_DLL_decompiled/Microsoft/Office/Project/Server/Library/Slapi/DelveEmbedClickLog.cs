using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

public class DelveEmbedClickLog : SPSimpleUsageEvent
{
	internal Guid DelveEmbedId;

	internal string TargetUrl;

	internal string LinkType;

	internal bool Redirected;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("DelveEmbedId", DelveEmbedId);
			dictionary.Add("TargetUrl", TargetUrl);
			dictionary.Add("LinkType", LinkType);
			dictionary.Add("Redirected", Redirected);
			return dictionary;
		}
	}

	public DelveEmbedClickLog(Guid pDelveEmbedId, string pTargetUrl, string pLinkType, bool pRedirected)
	{
		DelveEmbedId = pDelveEmbedId;
		TargetUrl = pTargetUrl;
		LinkType = pLinkType;
		Redirected = pRedirected;
	}

	internal DelveEmbedClickLog()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("DelveEmbedClickLog", PropertyDictionary);
	}

	public static void WriteLog(Guid pDelveEmbedId, string pTargetUrl, string pLinkType, bool pRedirected)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("DelveEmbedId", pDelveEmbedId);
		dictionary.Add("TargetUrl", pTargetUrl);
		dictionary.Add("LinkType", pLinkType);
		dictionary.Add("Redirected", pRedirected);
		SPSimpleUsageEventLog.WriteLog("DelveEmbedClickLog", dictionary);
	}
}
