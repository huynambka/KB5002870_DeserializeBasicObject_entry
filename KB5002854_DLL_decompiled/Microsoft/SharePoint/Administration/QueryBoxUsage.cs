using System.Collections.Generic;

namespace Microsoft.SharePoint.Administration;

internal class QueryBoxUsage : SPSimpleUsageEvent
{
	internal string PageUrl;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PageUrl", PageUrl);
			return dictionary;
		}
	}

	public QueryBoxUsage(string pPageUrl)
	{
		PageUrl = pPageUrl;
	}

	internal QueryBoxUsage()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("QueryBoxUsage", PropertyDictionary);
	}

	public static void WriteLog(string pPageUrl)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PageUrl", pPageUrl);
		SPSimpleUsageEventLog.WriteLog("QueryBoxUsage", dictionary);
	}
}
