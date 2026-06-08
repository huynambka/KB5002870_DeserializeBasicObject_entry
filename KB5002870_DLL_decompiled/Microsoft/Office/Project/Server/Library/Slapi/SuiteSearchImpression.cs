using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SuiteSearchImpression : SPSimpleUsageEvent
{
	internal string PageImpressionId;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PageImpressionId", PageImpressionId);
			return dictionary;
		}
	}

	public SuiteSearchImpression(string pPageImpressionId)
	{
		PageImpressionId = pPageImpressionId;
	}

	internal SuiteSearchImpression()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SuiteSearchImpression", PropertyDictionary);
	}

	public static void WriteLog(string pPageImpressionId)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PageImpressionId", pPageImpressionId);
		SPSimpleUsageEventLog.WriteLog("SuiteSearchImpression", dictionary);
	}
}
