using System.Collections.Generic;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Project.Server.Library.Slapi;

internal class SuiteSearchClick : SPSimpleUsageEvent
{
	internal string PageImpressionId;

	internal string ClickBlockIndex;

	internal string ClickResultIndex;

	internal string ClickType;

	internal Dictionary<string, object> PropertyDictionary
	{
		get
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary.Add("PageImpressionId", PageImpressionId);
			dictionary.Add("ClickBlockIndex", ClickBlockIndex);
			dictionary.Add("ClickResultIndex", ClickResultIndex);
			dictionary.Add("ClickType", ClickType);
			return dictionary;
		}
	}

	public SuiteSearchClick(string pPageImpressionId, string pClickBlockIndex, string pClickResultIndex, string pClickType)
	{
		PageImpressionId = pPageImpressionId;
		ClickBlockIndex = pClickBlockIndex;
		ClickResultIndex = pClickResultIndex;
		ClickType = pClickType;
	}

	internal SuiteSearchClick()
	{
	}

	public override void WriteLog()
	{
		SPSimpleUsageEventLog.WriteLog("SuiteSearchClick", PropertyDictionary);
	}

	public static void WriteLog(string pPageImpressionId, string pClickBlockIndex, string pClickResultIndex, string pClickType)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary.Add("PageImpressionId", pPageImpressionId);
		dictionary.Add("ClickBlockIndex", pClickBlockIndex);
		dictionary.Add("ClickResultIndex", pClickResultIndex);
		dictionary.Add("ClickType", pClickType);
		SPSimpleUsageEventLog.WriteLog("SuiteSearchClick", dictionary);
	}
}
