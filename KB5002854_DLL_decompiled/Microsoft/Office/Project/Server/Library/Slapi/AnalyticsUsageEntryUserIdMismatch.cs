using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class AnalyticsUsageEntryUserIdMismatch : SPSimpleUsageEvent
{
	internal bool Anonymous;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("Anonymous", Anonymous);
			return dictionary;
		}
	}

	public AnalyticsUsageEntryUserIdMismatch(bool pAnonymous)
	{
		Anonymous = pAnonymous;
	}

	internal AnalyticsUsageEntryUserIdMismatch()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("AnalyticsUsageEntryUserIdMismatch", PropertyDictionary);
	}

	public static void WriteLog(bool pAnonymous)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("Anonymous", pAnonymous);
		SPSimpleUsageEventLog.WriteLog("AnalyticsUsageEntryUserIdMismatch", dictionary);
	}
}
