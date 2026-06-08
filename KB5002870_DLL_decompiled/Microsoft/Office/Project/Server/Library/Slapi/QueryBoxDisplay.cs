using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class QueryBoxDisplay : SPSimpleUsageEvent
{
	internal string WebTemplate;

	internal string PageTemplate;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("WebTemplate", WebTemplate);
			dictionary.Add("PageTemplate", PageTemplate);
			return dictionary;
		}
	}

	public QueryBoxDisplay(string pWebTemplate, string pPageTemplate)
	{
		WebTemplate = pWebTemplate;
		PageTemplate = pPageTemplate;
	}

	internal QueryBoxDisplay()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("QueryBoxDisplay", PropertyDictionary);
	}

	public static void WriteLog(string pWebTemplate, string pPageTemplate)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("WebTemplate", pWebTemplate);
		dictionary.Add("PageTemplate", pPageTemplate);
		SPSimpleUsageEventLog.WriteLog("QueryBoxDisplay", dictionary);
	}
}
